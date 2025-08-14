using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using static System.Collections.Specialized.BitVector32;

namespace CapaDeDatosActivosFijos
{
    public class clsActivosFijos : clsConectar
    {
        public clsActivosFijos(objGeneral obj)
            : base(obj)
        { }


        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //13/09/2016
        //******ActivosFijos/MantenimientoDepartamentos.aspx
        public DataSet ListaDepartamentos(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_DEPARTAMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DEPARTAMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //13/09/2016
        //******ActivosFijos/MantenimientoDepartamentos.aspx
        public Boolean GuardarDepartamentos(string sCodEmpresa, string sCodigoUsuario, string sCodDep, string sDecripcion, string sSolicitud, out string sCodDepartamento, DataTable dt,out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_MANT_DEPARTAMENTOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDecripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Dep_Codigo", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sCodDep;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodDepartamento = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GUARDA_DEP_UBICACION";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2)).Value = sCodDepartamento;
                    myCMD.Parameters.Add(new OracleParameter("pv_ubic_descripcion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["UBIC_DESCRIPCION"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                    OracleParameter paramter3 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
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
            cn.Close();
            return r;
        }

        //14/09/2019
        //******ActivosFijos/MantenimientoDepartamentos.aspx
        public DataSet ListaUbicacionesDepartamentos(string sCodigoDepartamento, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_UBICACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2)).Value = sCodigoDepartamento;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_UBICACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //13/09/2016
        //******ActivosFijos/MantenimientoCargos.aspx
        public DataSet ListaCargos(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CARGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CARGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //13/09/2016
        //******ActivosFijos/MantenimientoCargos.aspx
        public Boolean GuardarCargos(string sCodEmpresa, string sCodigoUsuario, string sCodCargoIngre, string sDecripcion,
                                     string sSolicitud, string sRemuneracion, string sCargoVinculado, string sTipoCargo, out string sCodCargo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_MANT_CARGOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Codigo", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = new OracleDecimal(Decimal.TryParse(sCodCargoIngre, out sDecimal) ? sDecimal : 0);


            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDecripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("Pn_Remuneracion", OracleDbType.Decimal)).Value = sRemuneracion;
            myCMD.Parameters.Add(new OracleParameter("Pv_CargoVinculado", OracleDbType.NVarchar2, 200)).Value = sCargoVinculado;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoCargo", OracleDbType.NVarchar2, 200)).Value = sTipoCargo;


            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodCargo = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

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

        //13/09/2016
        //******ActivosFijos/MantenimientoCargos.aspx
        public DataSet ListaUsuariosBienes(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_USUARIOS_BIENES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CARGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //13/09/2016
        //******ActivosFijos/MantenimientoCargos.aspx
        public DataSet ListaSucursales(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_OBTENER_SUCURSAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("c_sucursal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //13/09/2016
        //******ActivosFijos/MantenimientoCargos.aspx
        public Boolean GuardarUsuariosBienes(string sCodEmpresa, string sCodUsuBienes, string sID, string sNombres, string sDireccion, string sTelefono,
                                             string sCodCargo, string sCodDep, string sFechaIni, string sFechaFin, string sCodSucursal, string sEmail,
                                             string sSolicitud, out string sCodUsuB, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_MANT_USUARIOS_BIENES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Codigo", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = new OracleDecimal(Decimal.TryParse(sCodUsuBienes, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2, 200)).Value = sID;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 200)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_Direccion", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2, 200)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoCargo", OracleDbType.Decimal)).Value = sCodCargo;
            myCMD.Parameters.Add(new OracleParameter("Pn_DepCodigo", OracleDbType.Decimal)).Value = sCodDep;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pv_Email", OracleDbType.NVarchar2, 200)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodUsuB = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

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

        //14/09/2016
        //******ActivosFijos/AsignacionBienes.aspx
        public DataSet ListaBienesDevolucion(string sTipoFiltro, string sBieCodigo, string sCodEmpresa, string sCodUsuario, string sActivosBienesControl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTADO_BIENES_DEVOLUCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_filtro", OracleDbType.NVarchar2)).Value = sTipoFiltro;
            myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo", OracleDbType.NVarchar2)).Value = sBieCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_usu_codigo", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_bie_as", OracleDbType.NVarchar2)).Value = sActivosBienesControl;

            myCMD.Parameters.Add("C_LISTABIE_DEVOLUCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //14/09/2016
        //******ActivosFijos/AsignacionBienes.aspx
        public DataSet ListaBienesAsigna(string sCodEmpresa,string sCodigoUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTADO_BIENES_X_ASIGNAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_codigo", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add("C_LISTABIE_X_ASIGNAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //14/09/2016
        //******ActivosFijos/AsignacionBienes.aspx
        public DataSet CargarListadoUsuarios(string sCodEmpresa, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_LISTA_USUARIOS_SISTEMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //14/09/2016
        //******ActivosFijos/AsignacionBienes.aspx
        public Boolean GrabarCabContaTransa(string sCodEmpresa, string sCodigoUsuario, out string sSecDoc, string sFecha, string sCodUsuario, string sCodSucursalCab, string sObservaciones,
                                            string sDevolucion, string sCodDep, string sCodSucursalDet, DataSet dtDetalle, string sCodigoUsuDevolucion, string sIdAsignacion,
                                            string sNombreMaquina, string sActivosBienesControl,out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GRABAR_CABASIGBIENES", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_SecuenciaDoc", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("Pd_ab_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_usu_codigo", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal, 200)).Value = sCodSucursalCab;
            myCMD.Parameters.Add(new OracleParameter("Pv_ab_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pn_es_devolucion", OracleDbType.Decimal)).Value = sDevolucion;
            myCMD.Parameters.Add(new OracleParameter("Pn_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sCodDep;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = "0";
            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = "0";
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_devolucion", OracleDbType.Decimal)).Value = sCodigoUsuDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sSecDoc = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                for (int i = 0; i < dtDetalle.Tables["Bienes"].Rows.Count; i++)
                {
                    if (dtDetalle.Tables["Bienes"].Rows[i]["pv_estado"].ToString() == "A")
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GRABAR_DETASIGBIENES";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_usu_codigo", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodSucursalDet;
                        myCMD.Parameters.Add(new OracleParameter("Pv_SecuenciaDoc", OracleDbType.NVarchar2, 200)).Value = sSecDoc;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Bie_Codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_Bie_Codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_ab_observaciones", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_ab_observaciones"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pn_Valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sCodDep;
                        myCMD.Parameters.Add(new OracleParameter("Pv_CI_Documento ", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_CI_Documento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_es_devolucion", OracleDbType.Decimal)).Value = sDevolucion;

                        myCMD.Parameters.Add(new OracleParameter("pn_ubic_codigo", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_ubic_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_confidencialidad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_confidencialidad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_integridad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_integridad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_disponibilidad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_disponibilidad"].ToString();

                        myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_numero_solicitud"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_id"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_id_asignacion", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_id_asignacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_bodeguero", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_codigo_usu_bodeguero"].ToString();

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                        {
                            if (sPV_Error.Length != 0)
                            {
                                sPV_Error = "GUARDAR DETALLE : P_GRABAR_DETASIGBIENES : <br>" + sPV_Error;
                            }
                            if (sError.Length != 0)
                            {
                                sError = "ERROR GUARDAR DETALLE : P_GRABAR_DETASIGBIENES : <br>" + sError;
                            }
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        if (dtDetalle.Tables["Bienes"].Rows[i]["pv_estado"].ToString() == "D" && sDevolucion == "1")//--0 = Asignacion 1 Devolucion
                        {
                            myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GRABAR_DETASIGBIENES";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("pn_usu_codigo", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodSucursalDet;
                            myCMD.Parameters.Add(new OracleParameter("Pv_SecuenciaDoc", OracleDbType.NVarchar2, 200)).Value = sSecDoc;
                            myCMD.Parameters.Add(new OracleParameter("Pv_Bie_Codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_Bie_Codigo"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_ab_observaciones", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_ab_observaciones"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pn_Valor"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sCodDep;
                            myCMD.Parameters.Add(new OracleParameter("Pv_CI_Documento ", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_CI_Documento"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_es_devolucion", OracleDbType.Decimal)).Value = sDevolucion;

                            myCMD.Parameters.Add(new OracleParameter("pn_ubic_codigo", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_ubic_codigo"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_confidencialidad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_confidencialidad"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_integridad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_integridad"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_disponibilidad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_disponibilidad"].ToString();

                            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_numero_solicitud"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_id"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_id_asignacion", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_id_asignacion"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_bodeguero", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_codigo_usu_bodeguero"].ToString();

                            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                            if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                            {
                                if (sPV_Error.Length != 0)
                                {
                                    sPV_Error = "GUARDAR DETALLE : P_GRABAR_DETASIGBIENES : <br>" + sPV_Error;
                                }
                                if (sError.Length != 0)
                                {
                                    sError = "ERROR GUARDAR DETALLE : P_GRABAR_DETASIGBIENES : <br>" + sError;
                                }
                                myTrans1.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }

                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_ACTIVOSFIJOS.P_ACTUALIZA_ASIG_ESTADO_BIENES";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_asig_devolu", OracleDbType.Decimal)).Value = sDevolucion;
                    myCMD.Parameters.Add(new OracleParameter("pn_id_asignacion", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_id_asignacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pv_estado"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_bi_codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_Bie_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_rechaza", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones_rechazo", OracleDbType.NVarchar2)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_ab_observaciones"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_ab_documento", OracleDbType.NVarchar2)).Value = sSecDoc;

                    OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (sActivosBienesControl == "A")
                {
                    if (sDevolucion == "0")//--Asignacion
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_contabiliza_compras.conta_asigna_bienes";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_ASINACION", OracleDbType.NVarchar2)).Value = sSecDoc;

                        OracleParameter paramterErrorContaAsig = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorContaAsig.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramterErrorContaAsig.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorContaAsig.Value.ToString();
                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else//---Devolución
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_contabiliza_compras.conta_devolucion_bienes";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_DEVOLUCION", OracleDbType.NVarchar2)).Value = sSecDoc;

                        OracleParameter paramterErrorContaDev = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorContaDev.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramterErrorContaDev.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorContaDev.Value.ToString();
                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }
            else
            {
                if (sPV_Error.Length != 0)
                {
                    sPV_Error = "GUARDAR DATOS CABECERA : P_GRABAR_CABASIGBIENES : <br>" + sPV_Error;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR GUARDAR CABECERA : P_GRABAR_CABASIGBIENES : <br>" + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }


            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //15/09/2016
        //******ActivosFijos/AsignacionBienes.aspx
        public DataSet CargarDatosCabDetalle(string sCodEmpresa, string sSecuencia,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_DOCUMENTOS_BIENES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_SecuenciaDoc", OracleDbType.NVarchar2, 200)).Value = sSecuencia;

            myCMD.Parameters.Add("C_DOCUMENTO_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DOCUMENTO_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //15/09/2016
        //******ActivosFijos/BusquedaDocumentos.aspx
        public DataSet BusquedaDocumento(string sTipoBusqueda, string sCodEmpresa, string sCodUsuario,string sDevolucionAsignacion,string sFechaIni, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_DOCUMENTOS_BIENES_USU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_ab_devolucion", OracleDbType.Decimal)).Value = sDevolucionAsignacion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DOCUMENTO_CABECERA_usu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //Funciones Mantenimiento BODEGUEROS

        public DataSet ListaBodeguero(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_BODEGUEROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_BODEGUEROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean MantBodegueros(string sCodEmpresa, string sCodigoUsuario, string sCodUsu, string sFechaIni, string sFechaFin, 
                                      string sCodSuc, string sSolicitud, string sBodegueroPrincipal, string sTipoBodeguero, out string sPVError, out string sError)
        {
            //Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_MANT_BODEGUEROS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("Pn_Usu_Codigo", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodUsu);           
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodSuc);
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.Varchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pv_bdg_principal", OracleDbType.Varchar2, 200)).Value = sBodegueroPrincipal;
            myCMD.Parameters.Add(new OracleParameter("pv_bdg_tipo", OracleDbType.Varchar2, 200)).Value = sTipoBodeguero;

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
                cn.Close();
                return r;
            }
        }

        //FIN FUNCIONES MANTENIMIENTO BODEGUEROS

        //FUNCIONES MANTENIMIENTO GRUPOS DE BIENES

        public DataSet ListaGruposBienes(string sCodEmpresa, string sTipoDocumento, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GRUPOS_BIENES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_documento", OracleDbType.Decimal)).Value = sTipoDocumento;
            
            myCMD.Parameters.Add("C_GRUPOSBIE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean MantGruposBienes(string sCodEmpresa, string sCodigoUsuario, string sGBCod, string sGBDescripcion, string sCtaContable, string sVidaUtil, string sSolicitud, string sTipoVidaUtil, out string sPVError, out string sError)
        {
            //Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_MANT_GRUPOSBIE", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodEmpresa);
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("Pv_GB_Codigo", OracleDbType.Varchar2, 200)).Value = sGBCod;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.Varchar2, 200)).Value = sGBDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_CueCodigo", OracleDbType.Varchar2, 200)).Value = sCtaContable;
            myCMD.Parameters.Add(new OracleParameter("Pn_VidaUtil", OracleDbType.Decimal)).Value = sVidaUtil;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.Varchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_VIDA_UTIL", OracleDbType.Varchar2, 200)).Value = sTipoVidaUtil;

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

        //FIN FUNCIONES MANTENIMIENTO GRUPOS DE BIENES


        //19/09/2016
        //******ActivosFijos/BajaBienes.aspx
        public Boolean GrabarCabDetBajaBienes(string sCodEmpresa, string sCodigoUsuario, out string sSecDoc, string sFecha, string sCodUsuario, string sCodSucursalCab, string sObservaciones,
                                              string ActivosBienes, DataSet dtDetalle, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GRABAR_CABBAJABIENES", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_SecuenciaDoc", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("Pd_bb_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_usu_codigo", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal, 200)).Value = sCodSucursalCab;
            myCMD.Parameters.Add(new OracleParameter("Pv_ab_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sSecDoc = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                for (int i = 0; i < dtDetalle.Tables["Bienes"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GRABAR_DETBAJABIENES";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_SecuenciaDoc", OracleDbType.NVarchar2, 200)).Value = sSecDoc;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Bie_Codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_Bie_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_bb_Motivo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pv_bb_Motivo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_motivo_baja", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_codigo_motivo_baja"].ToString();

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                    if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                    {
                        if (sPV_Error.Length != 0)
                        {
                            sPV_Error = "GUARDAR DETALLE : P_GRABAR_DETBAJABIENES : <br>" + sPV_Error;
                        }
                        if (sError.Length != 0)
                        {
                            sError = "ERROR GUARDAR DETALLE : P_GRABAR_DETBAJABIENES : <br>" + sError;
                        }
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (ActivosBienes == "A")
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CONTABILIZA_COMPRAS.conta_baja_bienes";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_BAJA", OracleDbType.NVarchar2)).Value = sSecDoc;

                    OracleParameter paramterErrorContaDev = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramterErrorContaDev.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPV_Error = paramterErrorContaDev.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorContaDev.Value.ToString();
                    if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }
            }
            else
            {
                if (sPV_Error.Length != 0)
                {
                    sPV_Error = "GUARDAR DATOS CABECERA : P_GRABAR_CABBAJABIENES : <br>" + sPV_Error;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR GUARDAR CABECERA : P_GRABAR_CABBAJABIENES : <br>" + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }


            myTrans1.Commit();

            return r;
        }

        //20/09/2016
        //******ActivosFijos/IngresoSerialBienes.aspx
        public DataSet CargaListaBienes(string sCodigo , string sDescripcion, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CONSULTA_BIENES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //20/09/2016
        //******ActivosFijos/IngresoSerialBienes.aspx
        public Boolean GuardarSerial(string sCodigo,string sCodigoUsuario, string sSerial,out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_ACTUALIZA_SERIAL", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_SERIE", OracleDbType.NVarchar2, 200)).Value = sSerial;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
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


        public DataSet CargaListaBienesBajas(string sCodEmpresa, string sCodigo, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CONSULTA_BAJAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CAB_BAJAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_BAJAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet CargaListaAsignaReingBienes(string sCodEmpresa, string sCodigo, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CONSULTA_ASIG_REING_BIE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CAB_ASIG_REINGRESO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_ASIG_REINGRESO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--08/03/2019
        //--ActivosFijos/
        public DataSet ListausuariosPermisosActivos(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_USUARIOS_ACT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--08/03/2019
        //--ActivosFijos/
        public Boolean GuardarUsuarioActivosFijos(string sAccion, string sCodigoUsuario,string sCodigoEmpresa, string sCodigoSucursal, 
                                                  string sCodigoAgencia, string sCodigoUsuarioAsigna, string sTerminal, 
                                                  out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GRABAR_USUARIO_ACT", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_asigna", OracleDbType.Decimal)).Value = sCodigoUsuarioAsigna;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**11/03/2018
        //****ActivosFijos/SolicitudCompras.aspx
        public DataSet ListaUsuariosDep(string sCodigoEmpresa, string sDepCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_USU_DEP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sDepCodigo;

            myCMD.Parameters.Add("C_LISTAUSUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**11/03/2018
        //****ActivosFijos/SolicitudCompras.aspx
        public DataSet Tipo_documentos(string sCodEmp, string sTipoDocModulo, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_OBTIENE_TIPO_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_doc_modulo", OracleDbType.NVarchar2, 100)).Value = sTipoDocModulo;

            myCMD.Parameters.Add("c_obtiene_tipo_doc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //**11/03/2019
        //****ActivosFijos/SolicitudCompras.aspx
        public Boolean GuardarSolicitudCompra(string sAccion,string sCodigoEmpresa,string sCodigoSucursal, string sCodigoUsuario, 
                                              string sTipoDocCodigo, string sMotivo,string sUsuarioDestino, string sEstado, 
                                              string sInputNumeroSolicitud, DataTable dtDetalle, out string sOutNumeroSolicitud, 
                                              out string sPV_Error, out string sError)
        {
            Decimal sDecimal;

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 100)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal, 200)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_doc_codigo", OracleDbType.NVarchar2, 200)).Value = sTipoDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_motivo", OracleDbType.NVarchar2, 200)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_destino", OracleDbType.Decimal)).Value = sUsuarioDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;

            OracleParameter paramterNumeroSolicitud = myCMD.Parameters.Add("Pn_numero_solicitud", OracleDbType.Decimal);
            paramterNumeroSolicitud.Direction = ParameterDirection.InputOutput;
            paramterNumeroSolicitud.Value = new OracleDecimal(Decimal.TryParse(sInputNumeroSolicitud, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutNumeroSolicitud = paramterNumeroSolicitud.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroSolicitud.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                if (dtDetalle != null)
                {
                    for (int i = 0; i < dtDetalle.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_DETALLE";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("Pv_tipo_doc_codigo", OracleDbType.NVarchar2, 200)).Value = sTipoDocCodigo;
                        myCMD.Parameters.Add(new OracleParameter("Pn_numero_solicitud", OracleDbType.Decimal)).Value = sOutNumeroSolicitud;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Dep_Codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Rows[i]["DEP_CODIGO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_usuario_destino", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["USUARIO_DESTINO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_gb_codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Rows[i]["GB_CODIGO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_descripcion", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Rows[i]["DESCRIPCION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_cantidad", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["CANTIDAD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_prioridad", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Rows[i]["PRIORIDAD"].ToString();

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_categoria", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["CODIGO_CATEGORIA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_software", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["CODIGO_SOFTWARE"].ToString();

                        myCMD.Parameters.Add(new OracleParameter("pv_amortizacion", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["AMORTIZACION"].ToString();

                        OracleParameter paramterErroDetalle = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErroDetalle.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();
                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                        {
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
            cn.Close();
            return r;
        }

        //**12/03/2018
        //****ActivosFijos/BandejaSolicitudCompras.aspx
        //****ActivosFijos/PopupDetalleSolicitudCompra.aspx
        public DataSet ConsultaBandeja(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sTipoBusqueda, string sTipoDocCodigo, string sNumeroSolicitud,
                                         string sFechaInicial, string sFechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CONSULTA_SOLI_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_busqueda", OracleDbType.NVarchar2, 10)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_doc_codigo", OracleDbType.NVarchar2, 10)).Value = sTipoDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterErroDetalle = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterErroDetalle.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();

            return dt;
        }

        //**12/03/2018
        //****ActivosFijos/SolicitudCompras.aspx
        public DataSet ConsultaSolicitud(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sTipoBusqueda, string sTipoDocCodigo, string sNumeroSolicitud,
                                         string sFechaInicial, string sFechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CONSULTA_SOLICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_busqueda", OracleDbType.NVarchar2, 10)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_doc_codigo", OracleDbType.NVarchar2, 10)).Value = sTipoDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterErroDetalle = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterErroDetalle.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();

            return dt;
        }

        //**12/03/2018
        //****ActivosFijos/SolicitudCompras.aspx
        public DataSet ListaUsuariosSistema(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_USUARIOS_SISTEMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
           
            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**13/03/2018
        //****ActivosFijos/SolicitudCompras.aspx
        public DataSet ListaPrioridades(string sParametro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_nominas.p_lst_tablas_comunes", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("parametro", OracleDbType.Decimal)).Value = sParametro;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**13/03/2018
        //****ActivosFijos/SolicitudCompras.aspx
        public DataSet AutorizaUsuario(string sCodigoEmpresa, string sCodigoUsuario, out string sAutorizados,out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_USUARIOS_AUTORIZADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterAutorizado= myCMD.Parameters.Add("pv_autorizado", OracleDbType.NVarchar2, 100);
            paramterAutorizado.Direction = ParameterDirection.Output;

            OracleParameter paramterErroDetalle = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterErroDetalle.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sAutorizados = paramterAutorizado.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterAutorizado.Value.ToString();
            sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();

            return dt;
        }

        //**14/03/2018
        //****ActivosFijos/PopupDetalleSolicitudCompra.aspx
        public Boolean ActualizaEstadosDetalleSoliCompra(string sCodigoEmpresa, string sTipoDocCodigo, string sNumeroSolicitud,
                                                         string sUsuarioActualiza, DataTable dt, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_ACT_SOLI_DETALLE";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_doc_codigo", OracleDbType.NVarchar2, 10)).Value = sTipoDocCodigo;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 10)).Value = dt.Rows[i]["pv_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_usu_act_estado", OracleDbType.Decimal)).Value = sUsuarioActualiza;
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_observacion_act", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_observacion_act"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado_proceso", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_estado_proceso"].ToString();

                myCMD.Parameters.Add(new OracleParameter("pv_dep_cod_realiza_comp", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_dep_cod_realiza_comp"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_realiza_comp", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_usu_realiza_comp"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cantidad_entrega", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_cantidad_entrega"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cantidad_realiza_compra", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_cantidad_realiza_compra"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado_realiza_compra", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["pv_estado_realiza_compra"].ToString();
                
                OracleParameter paramterErroDetalle = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterErroDetalle.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }


            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ACTIVOSFIJOS.P_ACT_SOLI_CABECERA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_doc_codigo", OracleDbType.NVarchar2, 200)).Value = sTipoDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
           
            OracleParameter paramterErroCabecera = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterErroCabecera.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterErroCabecera.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroCabecera.Value.ToString();
            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**18/03/2019
        //****ActivosFijos/TramiteSolicitudActivos.aspx
        public DataSet ListaActivosFijosEntrega(string sEstado, string sEstadoProceso, string sCodigoUsuarioDestino, string sTipoDocCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_ACT_SOLI_ENTREGA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 10)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_proceso", OracleDbType.NVarchar2, 10)).Value = sEstadoProceso;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_destino", OracleDbType.Decimal)).Value = sCodigoUsuarioDestino;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_codigo", OracleDbType.NVarchar2)).Value = sTipoDocCodigo;

            myCMD.Parameters.Add("C_ACT_SOLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**18/04/2019
        //****ActivosFijos/TramiteSolicitudCompra.aspx
        public Boolean GuardarTramiteCompra(string sAccion, string sCodigoUsuario, string sCodigoEmpresa,
                                            string sCodigoSucursal,string sCodigoMaquina,string sEstado, string sDescripcionTramiCompra, 
                                            DataTable dtProveedores, DataTable dtDetalle,string sInputCodigoTramiteCompra,out string sOutCodigoTramiteCompra,
                                            out string sPV_Error, out string sError)
        {
            string sPrimeraVez = "S";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sOutCodigoTramiteCompra = "";
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dtProveedores.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_CAB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2)).Value = dtProveedores.Rows[i]["PROV_CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dtProveedores.Rows[i]["VALOR"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = dtProveedores.Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pv_descripcion_trami_compra", OracleDbType.NVarchar2)).Value = sDescripcionTramiCompra;
                myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2)).Value = sPrimeraVez;

                OracleParameter paramterCodigoTramiComp = myCMD.Parameters.Add("pn_act_codigo_tramite_comp", OracleDbType.Decimal);
                paramterCodigoTramiComp.Direction = ParameterDirection.InputOutput;
                paramterCodigoTramiComp.Value = sInputCodigoTramiteCompra.Length == 0 ? "-1" : sInputCodigoTramiteCompra;

                OracleParameter paramterErroDetalle = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterErroDetalle.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutCodigoTramiteCompra = paramterCodigoTramiComp.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoTramiComp.Value.ToString();
                sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                sPrimeraVez = "N";

                sInputCodigoTramiteCompra = sOutCodigoTramiteCompra;
            }

            for (int i = 0; i < dtDetalle.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_DET";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sOutCodigoTramiteCompra;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["NUMERO_SOLICITUD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["ID"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pv_gb_codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Rows[i]["GB_CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cantidad_realiza_compra", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["CANTIDAD_REALIZA_COMPRA"].ToString();
                
                OracleParameter paramterErroDetalle = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterErroDetalle.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();
                if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**22/04/2019
        //****ActivosFijos/TramiteSolicitudActivos.aspx
        public DataSet BusquedaTramiteActFijos(string sTipoBusqueda, string sCodigoTramiteCompra, string sFechaInicial, string sFechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_TRAMITE_COMPRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sCodigoTramiteCompra;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterErroDetalle = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterErroDetalle.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();

            return dt;
        }

        //**22/04/2019
        //****ActivosFijos/TramiteSolicitudActivos.aspx
        public DataSet BusquedaAdjudicacionCompra(string sTipoBusqueda, string sActCodigoTramiteComp, string sFechaInicial, string sFechaFinal, string sEstadoTramiComp, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_BUSCA_TRAMITE_COMPRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sActCodigoTramiteComp;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_estado_tramite_comp", OracleDbType.NVarchar2)).Value = sEstadoTramiComp;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterErroDetalle = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterErroDetalle.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();

            return dt;
        }

        //**23/04/2019
        //****ActivosFijos/AdjudicacionCompra.aspx
        public Boolean ActualizarTramiteCompra(string sActCodigoTramiteComp, string sCodigoUsuario, string sCodigoSucursal, string sNombreMaquina,
                                               DataTable dt,out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_ACTUALIZA_TRAMITE_COMPRA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sActCodigoTramiteComp;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_actualiza", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_observaciones_actualiza"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_actualiza", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_actualiza", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maq_actualiza", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_prov_codigo"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**01/05/2019
        //****ActivosFijos/AdjudicacionCompra.aspx
        public DataSet BusquedaProformasCompra(string sTipoBusqueda, string sNumeroSolicitud, string sId, string sCodigoUsuario,
                                               string sDepatarmentoCodigo, string sFechaInicial, string sFechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_BUSCA_PROFORMA_COMPRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sId;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2)).Value = sDepatarmentoCodigo;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterErroDetalle = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterErroDetalle.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErroDetalle.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErroDetalle.Value.ToString();

            return dt;
        }


        //**13/05/2019
        //****ActivosFijos/AutorizacionCompra.aspx
        public DataSet ListaComprasAdjudicacion(string sCodigoUsuario, string sTipoDocCodigo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_ACT_COMP_ADJU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_codigo", OracleDbType.NVarchar2)).Value = sTipoDocCodigo;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_ACT_COMP_ADJU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**23/04/2019
        //****ActivosFijos/AdjudicacionCompra.aspx
        public Boolean ActualizaAutorizacionCompra(string sCodigoUsuario, string sCodigoSucursal, string sNombreMaquina,
                                                   DataTable dt, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_ACTUALIZA_AUTO_COMPRA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_act_codigo_tramite_comp"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_autoriza", OracleDbType.NVarchar2)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_autoriza", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maq_autotriza", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_autoriza", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_observaciones_autoriza"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_prov_codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_autoriza_obs", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_autoriza_obs"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //**15/05/2019
        //****Compras/PopupBuscaComprasAutorizadas.aspx
        public DataSet ListaComprasAutorizadas(string sTipoBusqueda, string sCodigoUsuario, string sActCodigoTramiteComp, string sFechaInicial, 
                                               string sFechaFinal, string sCodigoProveedor, string sTipoDocCodigo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_COMPRAS_AUTORIZADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 10)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sActCodigoTramiteComp.Length == 0 ? "0" : sActCodigoTramiteComp;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_auto_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_auto_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 10)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_codigo", OracleDbType.NVarchar2)).Value = sTipoDocCodigo;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_COMP_AUTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**16/05/2019
        //****Compras/PopupBuscaComprasAutorizadas.aspx
        public DataSet ListaActivosAutorizadas(string sTipoBusqueda, string sNumeroSolicitud, string sFechaInicial,
                                               string sFechaFinal, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_ACTIVOS_ENTREGA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 20)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud.Length == 0 ? "0" : sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_ACT_SOLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**23/04/2019
        //****ActivosFijos/AdjudicacionCompra.aspx
        public Boolean ActualizaAutorizacionCompra(string sEstado, string sCodigoEmpresa, string sCodigoSucursal,
                                                  string sCodigoUsuario, string sNombreMaquina, string sIDAsignacion,
                                                  string sTipoProceso, DataTable dt,
                                                  out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_INGRESO_ASIGNACION_BIENES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_SOLICITUD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dt.Rows[i]["ID"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 5)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pv_bi_codigo", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["BIE_CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pn_id_asignacion", OracleDbType.Decimal)).Value = sIDAsignacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_asigna", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_USUARIO_ASIGNA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_proceso", OracleDbType.NVarchar2)).Value = sTipoProceso;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**17/09/2019
        //****ActivosFijos/SolicitudCompras.aspx
        public Boolean EliminarRegistroSoliCompra(string sActCodigoTramiteComp, string sNumeroSolicitud, string sID, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_ELIMINA_REG_DET_SOLI_COMP", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sActCodigoTramiteComp;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sID;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //**21/05/2019
        //****Compras/TramiteSolicitudActivosFijos.aspx
        public DataSet ListaActivosDisponibles(string sTipoBusqueda, string sCodigoEmpresa,string sCodigoUsuario, string sCodigoGrupoBien, string sCodigoEstadoBien, 
                                               out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_ACTIVOS_DISP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_grupo_bien", OracleDbType.NVarchar2, 20)).Value = sCodigoGrupoBien;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_bien", OracleDbType.NVarchar2, 5)).Value = sCodigoEstadoBien;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LST_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**22/05/2019
        //****ActivosFijos/AsignacionBienes.aspx
        public DataSet ListActivosUsuario(string sCodigoUsuarioAsignado, string sTipoProceso, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_BUSCA_ACTIVOS_ASIGNADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_asignado", OracleDbType.Decimal)).Value = sCodigoUsuarioAsignado;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_proceso", OracleDbType.NVarchar2)).Value = sTipoProceso;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LST_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**23/05/2019
        //****ActivosFijos/TransferenciaBienes.aspx
        public DataSet ListaCabBienesUsuario(string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LST_CAB_BIENES_ASIG_USU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LST_ASIGNADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**23/05/2019
        //****ActivosFijos/TransferenciaBienes.aspx
        public DataSet ListaDetBienesUsuario(string sCodigoEmpresa, string sCodigoUsuario, string sAbDocumento, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LST_DET_BIENES_ASIG_USU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_ab_documento", OracleDbType.NVarchar2)).Value = sAbDocumento;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LST_DET_ASIGNADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**23/05/2019
        //****ActivosFijos/TransferenciaBienes.aspx
        public Boolean GuardarTransferencia(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario,string sNombreMaquina, 
                                            string sCodigoUsuarioDestino,string sCodigoSucursalDestino, string sDepartamentoDestino, DataTable dt, 
                                            out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_INGRESO_TRANSFERENCIA_BIENES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_numero_solicitud"].ToString().Length == 0 ? "-1" : dt.Rows[i]["pn_numero_solicitud"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_id"].ToString().Length == 0 ? "-1" : dt.Rows[i]["pn_id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_cantidad"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_observaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_bie_codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_ab_documento", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_ab_documento"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_tran", OracleDbType.Decimal)).Value = sCodigoUsuarioDestino;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal_tran", OracleDbType.Decimal)).Value = sCodigoSucursalDestino;
                myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo_trans", OracleDbType.NVarchar2)).Value = sDepartamentoDestino;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //**23/05/2019
        //****ActivosFijos/TransferenciaBienes.aspx
        public DataSet ListaBienesTransferencia(string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LST_BIENES_TRANS_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_tran", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LST_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }


        //**23/05/2019
        //****ActivosFijos/TransferenciaBienes.aspx
        public Boolean ActtualizaAceptaTransferencia(string sCodigoUsuario, DataTable dt, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_ACTUALIZA_TRANS_BIENES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_acepta_rechaza", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_obs_rechazo_autoriza", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_obs_rechazo_autoriza"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_bie_codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_ab_documento", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_ab_documento"].ToString();
                
                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**27/05/2019
        //****Compras/lstActivos.aspx
        public DataSet DatosSolicitudCompra(string sNumeroFactEstablecimiento, string sNumeroFactPuntoEmision,string sNumeroFactSecuencia, string sCodigoProveedor, string sTipoDocCodigo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_DETALLE_ACIVOS_COMPRAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_ccom_num_fac_establ", OracleDbType.NVarchar2)).Value = sNumeroFactEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("pv_ccom_num_fac_puntoemite", OracleDbType.NVarchar2)).Value = sNumeroFactPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("pv_ccom_num_fac_secuencia", OracleDbType.NVarchar2)).Value = sNumeroFactSecuencia;
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_codigo", OracleDbType.NVarchar2)).Value = sTipoDocCodigo;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS_SOLI_COMP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_SOLICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }


        //**28/05/2019
        //****ActivosFijos/TramiteSolcitudActivosFijos.aspx
        public DataSet DatosUsuarioBodeguero(string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_USUARIOS_BODEGA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**29/05/2019
        //****ActivosFijos/IngresoSerialesBienes.aspx
        public Boolean IngresoComponentesBienes(string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,string sCodigoAgencia, string sCodigoMaquina, DataTable dt, 
                                                out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";
            
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_INGRESO_ACT_COMPONENTES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_componente", OracleDbType.NVarchar2)).Value = dt.Rows[i]["CODIGO_COMPONENTE"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["BIE_CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_decripcion_componente", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DECRIPCION_COMPONENTE"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_valor_componente", OracleDbType.Decimal)).Value = dt.Rows[i]["VALOR_COMPONENTE"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;

                myCMD.Parameters.Add(new OracleParameter("pv_es_activo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["ES_ACTIVO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_activo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["CODIGO_ACTIVO"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**28/05/2019
        //****ActivosFijos/TramiteSolcitudActivosFijos.aspx
        public DataSet ListaComponentes(string sCodigoBien, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_COMPONENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo", OracleDbType.NVarchar2)).Value = sCodigoBien;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**30/05/2019
        //****ActivosFijos/DevolucionBienes.aspx
        public DataSet ListaBodegueros(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_BODEGUEROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_BODEGUEROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**10/06/2019
        //****ActivosFijos/TramiteSolicitudActivosFijos.aspx
        public DataSet SecuencialAsignacion(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_SECUENCIA_ASIGNACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**18/06/2019
        //****ActivosFijos/IngresoSerialesBienes.aspx
        public DataSet ListaSoftwareLicencias(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_ACT_SOFT_LICEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //--31/07/2019
        //--ActivosFijos/ActContabilizaDepreciaciones.aspx
        public Boolean ContabilizaDepreciaciones(string sFecha, string sCodigoUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOS_INGRESO.P_CONTADEPBIE", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PD_FECHADEP", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**18/06/2019
        //****ActivosFijos/IngresoSerialesBienes.aspx
        public DataSet ListaGruposActivos(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_GRUPOS_ACTIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**20/09/2019
        //****ActivosFijos/TramiteSolicitudActivosFijos.aspx
        public DataSet ListaActivosAsigDevo(string sTipoBusqueda, string sCodigoUsuario,string sAbDocumento,string sTipoProceso, 
                                            out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_ACTIVOS_DEVOLUCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_ab_documento", OracleDbType.NVarchar2)).Value = sAbDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_proceso", OracleDbType.NVarchar2)).Value = sTipoProceso;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**25/05/2019
        //****ActivosFijos/IngresoSerialesBienes.aspx
        public Boolean ReasignacionComponentes(string sBieCodigoActual,string sBieCodigoAnterior, string sCodigoUsuario, string sCodigoEmpresa, 
                                               string sCodigoSucursal, string sCodigoAgencia, string sCodigoMaquina, DataTable dt,
                                               out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_REASIGNACION_COMPONENTES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo_act", OracleDbType.NVarchar2)).Value = sBieCodigoActual;
                myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo_ant", OracleDbType.NVarchar2)).Value = sBieCodigoAnterior;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_componente", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_componente"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //--31/07/2019
        //--ActivosFijos/IngresoBienesControl.aspx
        public Boolean GuardarBienesControl(string sAccion, string sDescripcion, string sSerie, string sActivoBienControl,
                                            string sCodigoEmpresa, string sDiCodigo, string sCodigoUsuario, string sBieValor,string sBieBaja, 
                                            string sCodigoSucursal, string sCodigoDepartamento, string sCiCodigo, 
                                            string sBienCodigoInput, string sPrograma, string sVersion, string sNombreVersion,string sLicencia, 
                                            string sEsSoftware, string sCodigoAgencia,string sCodigoMaquina,string sNumeroCompra, string sVidaUtil, 
                                            string sTipoVidaUtil,string sFechaCommpra, string sFechaVencimiento,
                                            out string sBienCodigoOutPut, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GUADAR_ACT_BIENES_CONTROL", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_bie_descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_bie_serie", OracleDbType.NVarchar2)).Value = sSerie;
            myCMD.Parameters.Add(new OracleParameter("pv_bie_as", OracleDbType.NVarchar2)).Value = sActivoBienControl;
            myCMD.Parameters.Add(new OracleParameter("pv_di_codigo", OracleDbType.NVarchar2)).Value = sDiCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_bie_valor", OracleDbType.Decimal)).Value = sBieValor;
            myCMD.Parameters.Add(new OracleParameter("pv_bie_baja", OracleDbType.NVarchar2)).Value = sBieBaja;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2)).Value = sCodigoDepartamento;
            myCMD.Parameters.Add(new OracleParameter("pv_ci_documento", OracleDbType.NVarchar2)).Value = sCiCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_programa", OracleDbType.NVarchar2)).Value = sPrograma;
            myCMD.Parameters.Add(new OracleParameter("pv_version", OracleDbType.NVarchar2)).Value = sVersion;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_version", OracleDbType.NVarchar2)).Value = sNombreVersion;
            myCMD.Parameters.Add(new OracleParameter("pv_licencia", OracleDbType.NVarchar2)).Value = sLicencia;
            myCMD.Parameters.Add(new OracleParameter("pv_es_software", OracleDbType.NVarchar2)).Value = sEsSoftware;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_ccom_documento", OracleDbType.NVarchar2)).Value = sNumeroCompra;

            myCMD.Parameters.Add(new OracleParameter("pn_vida_util", OracleDbType.Decimal)).Value = sVidaUtil;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_vida_util", OracleDbType.NVarchar2)).Value = sTipoVidaUtil;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_compra", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCommpra).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vencimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy")));

            OracleParameter paramterBienCodigo = myCMD.Parameters.Add("pv_bie_codigo", OracleDbType.NVarchar2, 200);
            paramterBienCodigo.Direction = ParameterDirection.InputOutput;
            paramterBienCodigo.Value = sBienCodigoInput;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sBienCodigoOutPut = paramterBienCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterBienCodigo.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**28/10/2022
        //****ActivosFijos/IngresoBienesControl.aspx
        public Boolean GuardarBienesControlMasivo(string sAccion, string sNumeroCompra,string sFechaCompra,string sFechaVencimiento, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, 
                                                  string sCodigoMaquina, DataTable dt, string sBienCodigoInput, out string sBienCodigoOutPut, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;

            sPV_Error = "";
            sError = "";
            sBienCodigoOutPut = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GUADAR_ACT_BIENES_CONTROL";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_bie_descripcion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_bie_descripcion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_bie_serie", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_bie_serie"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_bie_as", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_bie_as"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_di_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_di_codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_bie_valor", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_bie_valor"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_bie_baja", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_bie_baja"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_dep_codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_ci_documento", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_ci_documento"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_programa", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_programa"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_version", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_version"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_version", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_nombre_version"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_licencia", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_licencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_es_software", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_es_software"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_ccom_documento", OracleDbType.NVarchar2)).Value = sNumeroCompra;

                myCMD.Parameters.Add(new OracleParameter("pn_vida_util", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_vida_util"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_vida_util", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_tipo_vida_util"].ToString();

                myCMD.Parameters.Add(new OracleParameter("pd_fecha_compra", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCompra).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_vencimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy")));

                OracleParameter paramterBienCodigo = myCMD.Parameters.Add("pv_bie_codigo", OracleDbType.NVarchar2, 200);
                paramterBienCodigo.Direction = ParameterDirection.InputOutput;
                paramterBienCodigo.Value = sBienCodigoInput;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sBienCodigoOutPut = paramterBienCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterBienCodigo.Value.ToString();
                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //20/09/2016
        //******ActivosFijos/IngresoSerialBienes.aspx
        public DataSet ListaActivosBienes(string sTipoBusqueda, string sFiltro, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CONSULTA_ACTIVOS_BIENES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BUSQUEDA", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**20/09/2016
        //******ActivosFijos/lstActivos.aspx
        public DataSet CuentasContablesActivos(string sTipoFiltro, string sCodigoDescripcion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTADO_CUENTAS_ACTIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_filtro", OracleDbType.NVarchar2, 200)).Value = sTipoFiltro;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_codio_descrip", OracleDbType.NVarchar2, 200)).Value = sCodigoDescripcion;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**20/09/2016
        //******ActivosFijos/ImpresionCodigoBarras.aspx
        public DataSet ListaBienesImpresion(string sTipoBusqueda, string sCodigo,string sDescripcion, string sCodigoSucursal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CONSULTA_BIENES_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BUSQUEDA", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--BIENES DE CONTROL
        //**18/02/2020
        //******ActivosFijos/TramiteSolicitudActivosFijos.aspx
        public DataSet ListaBienesControl(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_BIENES_CONTROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**18/03/2020
        //******ActivosFijos/PopupBuscaComprasAutorizadas.aspx
        public DataSet ListaDetalleActivosFijos(string sCodigoTramiteCompra, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_DET_ACTIVOS_FIJOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sCodigoTramiteCompra;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--19/03/2020
        //--ActivosFijos/ActAnulacionSoliActivosSuministros.aspx
        public Boolean EliminaSoliActivosSuministros(string sCodigoTramiteCompra, string sCodigoProveedor, string sObservaciones, 
                                                     string sActivoSuministros, string sCodigoEmpresa, string sCodigoSucursal, 
                                                     string sCodigoAgencia, string sCodigoUsuario, string sCodigoMaquina, 
                                                     out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_ELIMINA_SOLI_COMP_ACT_SUMI", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_cod_tramite_compra", OracleDbType.Decimal)).Value = sCodigoTramiteCompra;
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_activos_suministros", OracleDbType.NVarchar2)).Value = sActivoSuministros;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**22/01/2021
        //******Compras/lstActivos.aspx
        public DataSet ListaSubclasificacion(string sCueCodigo, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LST_ACT_SUBCLASIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2)).Value = sCueCodigo;
            
            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--23/02/2021
        //--ActivosFijos/ActCreacionAsignacionSubclaAct.aspx
        public Boolean GuardarEliminarSubclasificacion(string sAccion, string sInputCodigoSubcla, string sDescripcion, string sEstado,
                                                       out string sOutCodigoSubcla, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GUARDAR_SUBCLASIFICACION_ACT", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("pn_codigo_subcla_activos", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = sInputCodigoSubcla.Length == 0 ? "-1" : sInputCodigoSubcla;


            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutCodigoSubcla = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**23/02/2021
        //--ActivosFijos/ActCreacionAsignacionSubclaAct.aspx
        public DataSet ListaSubclaMantenimiento(string sTipoBusqueda,string sEstado, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LST_SUBCLASIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--23/02/2021
        //--ActivosFijos/ActCreacionAsignacionSubclaAct.aspx
        public Boolean GuardarEliminarSubclaCuentas(string sAccion, string sCodigoSubclasificacion, string sCodigoCuenta, string sOrden,
                                                    out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GUARDAR_SUBCLA_ACT_CUENTAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_subcla_activos", OracleDbType.Decimal)).Value = sCodigoSubclasificacion;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2)).Value = sCodigoCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_orden", OracleDbType.Decimal)).Value = sOrden;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**23/02/2021
        //--ActivosFijos/ActCreacionAsignacionSubclaAct.aspx
        public DataSet ListaSubclaCuentas(string sCodigoCuenta, string sPerCodigo, string sCodigoSucursal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LST_SUBCLA_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2)).Value = sCodigoCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sPerCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**20/08/2021
        //--ActivosFijos/SolicitudActivos.aspx
        public DataSet _listaCategoriasSoftware(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_CATEGORIAS_SOFTWARE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**20/08/2021
        //--ActivosFijos/SolicitudActivos.aspx
        public DataSet _listaSoftware(string sCodigoCategoria, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTA_SOFTWARE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_categoria", OracleDbType.Decimal)).Value = sCodigoCategoria;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--19/03/2020
        //--ActivosFijos/ActAnulacionSoliActivosSuministros.aspx
        public Boolean _anulaOrdenCompra(string sNumeroSolicitud, string sId, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_ANULA_ORDEN_COMPRA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sId;
            
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //02/08/2023
        //******ActivosFijos/DevolucionBienes.aspx
        public Boolean guardarCabDetDevolucion(string accion, string abFecha, string usuCodigo, string codigoSucursal, string abObservaciones,
                                               string codigoEmpresa, string abDevolucion, string depCodigo, string numeroSolicitud, string id, string codigoUsuDevuelve,
                                               string codigoUsuarioSesion, string nombreMaquina, string estado, string codigoDevolucionInput,
                                               string codigoUsuBodeguero, DataSet dtDetalle,
                                               out string codigoDevolucionOut, out string sPV_Error, out string sError)
        {
            int aux1 = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GRABAR_CAB_SOLI_DEV", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pd_ab_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(abFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_usu_codigo", OracleDbType.Decimal)).Value = usuCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_ab_observaciones", OracleDbType.NVarchar2, 200)).Value = abObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_ab_devolucion", OracleDbType.Decimal)).Value = abDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = depCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = id;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_devuelve", OracleDbType.Decimal)).Value = codigoUsuDevuelve;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_sesion", OracleDbType.Decimal)).Value = codigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 20)).Value = estado;

            OracleParameter paramterCODDEV = myCMD.Parameters.Add("pn_codigo_devolucion", OracleDbType.Decimal);
            paramterCODDEV.Direction = ParameterDirection.InputOutput;
            paramterCODDEV.Value = codigoDevolucionInput;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            codigoDevolucionOut = paramterCODDEV.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCODDEV.Value.ToString();

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                for (int i = 0; i < dtDetalle.Tables["Bienes"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_ACTIVOSFIJOS.P_GRABAR_DET_SOLI_DEV";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_devolucion", OracleDbType.Decimal)).Value = codigoDevolucionOut;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pv_bie_codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pv_bie_codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_ab_observaciones", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pv_ab_observaciones"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_ab_valor", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_ab_valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_ci_documento", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pv_ci_documento"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_ubic_codigo", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_ubic_codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_confidencialidad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_confidencialidad"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_integridad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_integridad"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_disponibilidad", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_disponibilidad"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_numero_solicitud"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_id"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_id_asignacion", OracleDbType.Decimal)).Value = dtDetalle.Tables["Bienes"].Rows[i]["pn_id_asignacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_bodeguero", OracleDbType.Decimal)).Value = codigoUsuBodeguero;
                    myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux1;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                    if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                    {
                        if (sPV_Error.Length != 0)
                        {
                            sPV_Error = "GUARDAR DETALLE : P_GRABAR_DET_SOLI_DEV : <br>" + sPV_Error;
                        }
                        if (sError.Length != 0)
                        {
                            sError = "ERROR GUARDAR DETALLE : P_GRABAR_DET_SOLI_DEV : <br>" + sError;
                        }
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }

                    aux1++;
                }
            }
            else
            {
                if (sPV_Error.Length != 0)
                {
                    sPV_Error = "GUARDAR DATOS CABECERA : P_GRABAR_CAB_SOLI_DEV : <br>" + sPV_Error;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR GUARDAR CABECERA : P_GRABAR_CAB_SOLI_DEV : <br>" + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }


            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //14/08/2023
        //******ActivosFijos/ActBusquedaSoliDevBienes.aspx
        public DataSet busquedaSoliDevolicionActivos(string sTipoBusqueda, string sCodEmpresa, string sCodUsuario, string sDevolucionAsignacion, string sFechaIni, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_DOCUMENTOS_SOLI_DEV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_ab_devolucion", OracleDbType.Decimal)).Value = sDevolucionAsignacion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DOCUMENTO_CABECERA_usu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //14/08/2023
        //******ActivosFijos/DevolucionBienes.aspx
        public DataSet datosCabDetalleSoliDev(string sCodEmpresa, string codigoDevolucion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_DOCUMENTOS_CAB_DET_SOLI_DEV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_devolucion", OracleDbType.Decimal)).Value = codigoDevolucion;

            myCMD.Parameters.Add("C_DOCUMENTO_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DOCUMENTO_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //14/08/2023
        //******ActivosFijos/ActBandejaDevolucionBienes.aspx
        public DataSet bandejaSoliDevolicionActivos(string sTipoBusqueda, string sCodEmpresa, string sDevolucionAsignacion, string sFechaIni, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_BANDEJA_SOLI_DEV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_ab_devolucion", OracleDbType.Decimal)).Value = sDevolucionAsignacion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DOCUMENTO_CABECERA_usu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //14/08/2023
        //******ActivosFijos/ActBandejaDevolucionBienes.aspx
        public Boolean aceptarDevolucion(string codigoDevolucion, string estado, string observaciones, string codigoEmpresa, string nombreMaquina, string codigoUsuario, string codigoSucursal,
                                         out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_GRABAR_RECEPCION_SOLI_DEV", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_devolucion", OracleDbType.Decimal)).Value = codigoDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pv_ab_observaciones", OracleDbType.NVarchar2)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }


        //14/08/2023
        //******ActivosFijos/TramiteSolicitudActivosFijos.aspx.aspx
        public DataSet datosUsuarioActivos(string codigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_DATOS_USUARIO_ACTIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

            myCMD.Parameters.Add("C_DATOS_USU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //14/08/2023
        //******ActivosFijos/TramiteSolicitudActivosFijos.aspx.aspx
        public DataSet UsuarioActivos(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_USUARIOS_ACTIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //14/08/2023
        //******~/Default2.aspx
        public DataSet verificaActBienesControlUsu(string codigoUsuario, out string mensaje, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_VERIFICA_ACTI_BIENES_CTRL_USU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            mensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //15/08/2023
        //******ActivosFijos/BajaBienes.aspx
        public DataSet listaActivosBienesBaja(string codigoEmpresa, string bieAs, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_LISTADO_ACTIVOS_BIENES_BAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_bie_as", OracleDbType.NVarchar2)).Value = bieAs;

            myCMD.Parameters.Add("C_LISTA_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
