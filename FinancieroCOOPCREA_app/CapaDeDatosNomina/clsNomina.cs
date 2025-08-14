using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosNomina
{
    public class clsNomina : clsConectar
    {
        public clsNomina(objGeneral obj)
            : base(obj)
        { }

        //**********************Mantenimiento Empleados 
        public DataSet ListarEmpleados(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_CONSULTA_EMPLEADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            /*OracleParameter parameter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;*/

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);
            //sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet CargaP_PROFESIONES(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_PROFESIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PROFESIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_INSTRUCCIONES(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("\"sisgem\".\"P_INSTRUCCIONES\"", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_INSTRUCCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_TIPOS_IDENTIFICA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_TIPOS_IDENTIFICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_IDENTIFICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_ESTADO_CIVIL(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_ESTADO_CIVIL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_ESTADO_CIVIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_TIPO_TIEMPO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_TIPO_TIEMPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPO_TIEMPO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet ListarTipoEmpleado(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_TIPO_EMPLEADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet ListarTablasComunes(string tabla, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_TABLAS_COMUNES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("Parametro", OracleDbType.Decimal).Value = tabla;
            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet BusquedaEmpleados(string sFilttro, string sTipoBusqueda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_BUSCA_EMPLEADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFilttro;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 10)).Value = sTipoBusqueda;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_busca_emp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarEmpleados(string sCodigoEmpresa, string sCodEmp, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_CARGAR_EMPLEADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("C_CARGAR_EMPLEADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_rubros_empl_especial", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_vinculados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cargos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_Encargos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_Act_Sectorial_Iess", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarTipoEmpleado(/*string sCodEmp,*/ out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_TIPO_EMPLEADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //myCMD.Parameters.Add(new OracleParameter("pn_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarCodDep(string sCodEmp, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_DEPARTAMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("C_LST_DEP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet GenCodEmp(string sCodEmpresa, out string sCodigoEmpleado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_SCL_CODIGO_EMPLEADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("pn_empresa", OracleDbType.Decimal).Value = sCodEmpresa;

            OracleParameter parameter2 = myCMD.Parameters.Add("pn_cod_empleado", OracleDbType.Decimal);
            parameter2.Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodigoEmpleado = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet ListarEstudiosSuperiores_Adicionales(string sEstudios, string sCodEmpl, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_EstudiosSup_Adicionales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmpl;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;
            myCMD.Parameters.Add("PV_ESTUDIOS", OracleDbType.NVarchar2).Value = sEstudios;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet ListarHistorialLaboral(string sCodEmpl, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_HIST_LABORAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmpl;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarRefPersonal(string sCodEmpl, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_REF_PESONAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmpl;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarCodParentesco(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_SOC_PARENTESCO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarDatosHijos(string sCodEmp, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_DATOS_HIJOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmp;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarBienEfectivo(string sCodEmp, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_BIEN_EFECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmp;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarPasivos(string sCodEmp, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_PASIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmp;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarTarjetasCredito(string sCodEmp, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_TARJETAS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmp;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarBienesInmuebles(string sCodEmp, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_BIENES_INMUEBLES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmp;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarBienesMuebles(string sCodEmp, string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_BIENES_MUEBLES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("PN_CODIGO_EMPLEADO", OracleDbType.Decimal).Value = sCodEmp;
            myCMD.Parameters.Add("PN_CODIGO_EMPRESA", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean MantEmpleado(string sAccion, string Pd_mcli_fecha_hora_sis, string Pn_codigo_usuario,
            string Pn_codigo_empresa, string Pn_codigo_sucursal, string Pn_codigo_agencia, string Pn_codigo_empleado,
            string Pv_codigo_referencia, string Pn_codigo_socio, string Pn_codigo_estado, string Pv_codigo_identificacion,
            string Pv_numero_identificacion, string Pv_mcli_apellido_pat, string Pv_mcli_apellido_mat, string Pv_mcli_nombres,
            string Pn_codigo_estado_civil, string Pv_genero, string Pn_codigo_profesion, string Pn_codigo_instruccion,
            string Pv_lugnaci, string Pv_nacionalidad, string Pd_fecnaci, string Pn_tipo_empleado, string Pv_dep_codigo,
            string Pn_codigo_cargo, string Pn_sueldo, string Pn_base_iess, string Pv_tipo_sangre, string Pd_fecha_ingreso,
            string Pd_fecha_salida, string Pv_motivo_salida, string Pv_aporta_iess, string Pn_porc_aporte_iess,
            string Pn_mcli_nucleo_familiar, string Pn_mcli_cargas_fami, string Pv_habilidades_especiales, string Pv_mcli_observac,
            string Pd_fecha_inicio_vive, string Pv_codigo_residencia, string Pv_tipo_tiempo, string Pn_tiempo_residencia,
            string Pv_lugar_dir, string Pv_calle_prin, string Pv_calle_secu, string Pv_numerocasa, string Pv_sector,
            string Pv_barrio, string Pv_referencia, string Pv_telefono_conv, string Pv_telefono_cel1, string Pv_telefono_cel2,
            string Pv_email, string Pv_mcli_lat, string Pv_mcli_long, string Pv_codigo_identif_cony, string Pv_numero_id_cony,
            string Pv_genero_cony, string Pn_codigo_profes_cony, string Pv_codigo_ocup_cony, string Pn_codigo_instruc_cony,
            string Pv_mcli_lugnaci_cony, string Pd_mcli_fecnaci_cony, string Pv_mcli_nombres_cony, string Pv_mcli_apellidos_cony,
            string Pv_trabaja_cony, string Pd_fecha_ini_trab_cony, string Pd_fecha_fin_trab_cony, string Pv_lugar_trabajo_cony,
            string Pv_cargo_cony, string Pv_sep_bienes_cony, string Pv_liquida_soc_conyu, string Pn_ingresos_conyuge, string Pv_tipo_discapacidad,
            string Pv_nro_carnet_conadis, string Pn_tipo_propidad_vive, out string PV_MENSAJE, out string PV_ERROR, out string sError,

            // DATOS ESTUDIOS GENERALES
            string sNombrePrimaria,
            string sLugarPrimaria, string sFechaIniPrimaria, string sFechaFinPrimaria, string sObservacionPrimaria, string sNombreSecundaria,
            string sLugarSecundaria, string sFechaIniSecundaria, string sFechaFinSecundaria, string sTituloSecundaria, string sObservacionSecundaria,
            //FIN DATOS ESTUDIOS GENERALES

            // DATOS ESTUDIOS SUPERIORES
            string primeraVez, DataTable dtSuperiores,
            //FIN DATOS ESTUDIOS SUPERIORES

            //DATOS ESTUDIOS ADICIONALES
            DataTable dtAdicionales,
            //FIN DATOS ESTUDIOS ADICIONALES

            //DATOS HISTORIAL LABORAL
            DataTable dtHistoLab,
            //FIN DATOS HISTORIAL LABORAL

            //DATOS REFERENCIAS PERSONALES
            DataTable dtRefPersonales,
            //FIN DATOS REFERENCIAS PERSONALES

            //DATOS HIJOS
            DataTable dtDatosHijos,
            //FIN DATOS HIJOS

            //DATOS BIENES INMUEBLES
            DataTable dtBienesInmuebles,
            //FIN DATOS BIENES INMUEBLES

            //DATOS BIENES MUEBLES
            DataTable dtBienesMuebles,
            //FIN DATOS BIENES MUEBLES

            //DATOS BIENES EFECTIVO
            DataTable dtEfectivo,
            //FIN DATOS BIENES EFECTIVO

            //DATOS PASIVOS
            DataTable dtPasivos,
            //FIN DATOS PASIVOS

            //DATOS TARJETAS DE CREDITO
            DataTable dtTarCred,
            //FIN DATOS TARJETAS DE CREDITO

            //--MOVIMIENTOS PERSONAL
            DataTable dtMovPersonalCargo,

            //--PERSONAL ENCARGOS
            DataTable dtMovPersonalEncargo,

            //--PERSONAL ClimaLaboral
            DataTable dtClimaLaboral,

            //--PERSONAL Desempeno
            DataTable dtDesem,

            //--PERSONAL Amonestacion
            DataTable dtAmonestacion,

            //--CAPACITACIONES
            DataTable dtCapacitaciones,

            string sCodigoMarcacionReloj, string sCuenNumeroCuenta,
            string sSucursalLabora, string sCodigoJefeInmediato,
            string Pv_hab_especial_sustituto, string Pv_hab_especial_discapacidad,
            string pn_Porcentaje_Discapacidad, string pv_Nombre_Sustituto, string pv_Id_Sustituto,
            string sFechaSeleccion, string sFechaReclutamiento, string nombreMaquina, string sAplicaBonificacionFormacion, string sTipoContratoEmpleado, string sCodigoActSectorialIess, string bonificacionEducacion, string bonificacionResponsabilidad,
            string actualizafechaEncargo, string fechaActualizaEncargo,
            out string sOUTFechaSeleccion, out string sOUTFechaReclutamiento
            )
        {
            int aux = 1;
            Decimal sDecimal;
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sOUTFechaSeleccion = "";
            sOUTFechaReclutamiento = "";
            if (sAccion == "GRABAR")
            {//GRABAR
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_EMPLEADOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pd_mcli_fecha_hora_sis", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_mcli_fecha_hora_sis).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = Pn_codigo_sucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = Pn_codigo_agencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_referencia", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_referencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = Pn_codigo_socio;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_estado", OracleDbType.Decimal)).Value = Pn_codigo_estado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_identificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = Pv_numero_identificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellido_pat", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellido_pat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellido_mat", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellido_mat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_nombres;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_estado_civil", OracleDbType.Decimal)).Value = Pn_codigo_estado_civil;
                myCMD.Parameters.Add(new OracleParameter("Pv_genero", OracleDbType.NVarchar2, 200)).Value = Pv_genero;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_profesion", OracleDbType.Decimal)).Value = Pn_codigo_profesion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_instruccion", OracleDbType.Decimal)).Value = Pn_codigo_instruccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugnaci", OracleDbType.NVarchar2, 200)).Value = Pv_lugnaci;
                myCMD.Parameters.Add(new OracleParameter("Pv_nacionalidad", OracleDbType.NVarchar2, 200)).Value = Pv_nacionalidad;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecnaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecnaci).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_tipo_empleado", OracleDbType.Decimal)).Value = Pn_tipo_empleado;
                myCMD.Parameters.Add(new OracleParameter("Pv_dep_codigo", OracleDbType.NVarchar2)).Value = Pv_dep_codigo;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_cargo", OracleDbType.Decimal)).Value = Pn_codigo_cargo;
                myCMD.Parameters.Add(new OracleParameter("Pn_sueldo", OracleDbType.Decimal)).Value = Pn_sueldo;
                myCMD.Parameters.Add(new OracleParameter("Pn_base_iess", OracleDbType.Decimal)).Value = Pn_base_iess;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_sangre", OracleDbType.NVarchar2, 5)).Value = Pv_tipo_sangre;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_ingreso).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_salida", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_salida).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_motivo_salida", OracleDbType.NVarchar2, 200)).Value = Pv_motivo_salida;
                myCMD.Parameters.Add(new OracleParameter("Pv_aporta_iess", OracleDbType.NVarchar2, 5)).Value = Pv_aporta_iess;
                myCMD.Parameters.Add(new OracleParameter("Pn_porc_aporte_iess", OracleDbType.Decimal)).Value = Pn_porc_aporte_iess.Length == 0 ? 0 : Convert.ToDecimal(float.Parse(Pn_porc_aporte_iess));
                myCMD.Parameters.Add(new OracleParameter("Pn_mcli_nucleo_familiar", OracleDbType.Decimal)).Value = Pn_mcli_nucleo_familiar.Length == 0 ? "0" : Pn_mcli_nucleo_familiar;
                myCMD.Parameters.Add(new OracleParameter("Pn_mcli_cargas_fami", OracleDbType.Decimal)).Value = Pn_mcli_cargas_fami.Length == 0 ? "0" : Pn_mcli_cargas_fami;

                myCMD.Parameters.Add(new OracleParameter("Pv_habilidades_especiales", OracleDbType.NVarchar2, 2)).Value = Pv_habilidades_especiales;
                myCMD.Parameters.Add(new OracleParameter("Pv_hab_especial_sustituto", OracleDbType.NVarchar2, 10)).Value = Pv_hab_especial_sustituto;
                myCMD.Parameters.Add(new OracleParameter("Pv_hab_especial_discapacidad", OracleDbType.NVarchar2, 10)).Value = Pv_hab_especial_discapacidad;


                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_observac", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_observac;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicio_vive", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_inicio_vive).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_residencia", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_residencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo", OracleDbType.NVarchar2, 5)).Value = Pv_tipo_tiempo;
                myCMD.Parameters.Add(new OracleParameter("Pn_tiempo_residencia", OracleDbType.Decimal)).Value = Pn_tiempo_residencia.Length == 0 ? "0" : Pn_tiempo_residencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_dir", OracleDbType.NVarchar2, 200)).Value = Pv_lugar_dir;
                myCMD.Parameters.Add(new OracleParameter("Pv_calle_prin", OracleDbType.NVarchar2, 200)).Value = Pv_calle_prin;
                myCMD.Parameters.Add(new OracleParameter("Pv_calle_secu", OracleDbType.NVarchar2, 200)).Value = Pv_calle_secu;
                myCMD.Parameters.Add(new OracleParameter("Pv_numerocasa", OracleDbType.NVarchar2, 200)).Value = Pv_numerocasa;
                myCMD.Parameters.Add(new OracleParameter("Pv_sector", OracleDbType.NVarchar2, 200)).Value = Pv_sector;
                myCMD.Parameters.Add(new OracleParameter("Pv_barrio", OracleDbType.NVarchar2, 200)).Value = Pv_barrio;
                myCMD.Parameters.Add(new OracleParameter("Pv_referencia", OracleDbType.NVarchar2, 200)).Value = Pv_referencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_conv", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_conv;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_cel1", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_cel1;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_cel2", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_cel2;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = Pv_email;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lat", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_lat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_long", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_long;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identif_cony", OracleDbType.NVarchar2, 50)).Value = Pv_codigo_identif_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_id_cony", OracleDbType.NVarchar2, 20)).Value = Pv_numero_id_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_genero_cony", OracleDbType.NVarchar2, 5)).Value = Pv_genero_cony;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_profes_cony", OracleDbType.Decimal)).Value = Pn_codigo_profes_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_ocup_cony", OracleDbType.NVarchar2, 50)).Value = Pv_codigo_ocup_cony;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_instruc_cony", OracleDbType.Decimal)).Value = Pn_codigo_instruc_cony.Length == 0 ? "0" : Pn_codigo_instruc_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lugnaci_cony", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_lugnaci_cony;
                myCMD.Parameters.Add(new OracleParameter("Pd_mcli_fecnaci_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_mcli_fecnaci_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres_cony", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_nombres_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellidos_cony", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellidos_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_trabaja_cony", OracleDbType.NVarchar2, 5)).Value = Pv_trabaja_cony;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ini_trab_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_ini_trab_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_fin_trab_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_fin_trab_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_trabajo_cony", OracleDbType.NVarchar2, 200)).Value = Pv_lugar_trabajo_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_cargo_cony", OracleDbType.NVarchar2, 200)).Value = Pv_cargo_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_sep_bienes_cony", OracleDbType.NVarchar2, 5)).Value = Pv_sep_bienes_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_liquida_soc_conyu", OracleDbType.NVarchar2, 5)).Value = Pv_liquida_soc_conyu;
                myCMD.Parameters.Add(new OracleParameter("Pn_ingresos_conyuge", OracleDbType.Decimal)).Value = (Decimal.TryParse(Pn_ingresos_conyuge, out sDecimal) ? sDecimal : 0);

                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_discapacidad", OracleDbType.NVarchar2, 200)).Value = Pv_tipo_discapacidad;

                myCMD.Parameters.Add(new OracleParameter("pn_Porcentaje_Discapacidad", OracleDbType.Decimal)).Value = pn_Porcentaje_Discapacidad;
                myCMD.Parameters.Add(new OracleParameter("pv_Nombre_Sustituto", OracleDbType.NVarchar2, 200)).Value = pv_Nombre_Sustituto;
                myCMD.Parameters.Add(new OracleParameter("pv_Id_Sustituto", OracleDbType.NVarchar2, 200)).Value = pv_Id_Sustituto;

                myCMD.Parameters.Add(new OracleParameter("Pv_nro_carnet_conadis", OracleDbType.NVarchar2, 30)).Value = Pv_nro_carnet_conadis;
                myCMD.Parameters.Add(new OracleParameter("Pn_tipo_propidad_vive", OracleDbType.Decimal)).Value = Pn_tipo_propidad_vive;

                OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter1.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pv_CodigoMarcacionReloj", OracleDbType.NVarchar2)).Value = sCodigoMarcacionReloj;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal_Labora", OracleDbType.Decimal)).Value = sSucursalLabora;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Cargo_JefeInm", OracleDbType.Decimal)).Value = sCodigoJefeInmediato;


                OracleParameter paramterFechaSeleccion = myCMD.Parameters.Add("Pd_Fecha_Seleccion", OracleDbType.Date);
                paramterFechaSeleccion.Direction = ParameterDirection.InputOutput;
                paramterFechaSeleccion.Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaSeleccion).ToString("dd/MM/yyyy")));

                OracleParameter paramterFechaReclutamiento = myCMD.Parameters.Add("Pd_Fecha_Reclutamiento", OracleDbType.Date);
                paramterFechaReclutamiento.Direction = ParameterDirection.InputOutput;
                paramterFechaReclutamiento.Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaReclutamiento).ToString("dd/MM/yyyy")));


                myCMD.Parameters.Add(new OracleParameter("Pv_AplicaBoniFormacion", OracleDbType.Varchar2)).Value = sAplicaBonificacionFormacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_TipoContratoEmpleado", OracleDbType.Varchar2)).Value = sTipoContratoEmpleado;
                myCMD.Parameters.Add(new OracleParameter("Pv_CodActSectorialIess", OracleDbType.Varchar2)).Value = sCodigoActSectorialIess;
                myCMD.Parameters.Add(new OracleParameter("Pn_Val_Bonif_Educacion", OracleDbType.Decimal)).Value = Convert.ToDecimal(bonificacionEducacion);
                myCMD.Parameters.Add(new OracleParameter("Pn_Val_Bonif_Responsabilidad", OracleDbType.Decimal)).Value = Convert.ToDecimal(bonificacionResponsabilidad);


                OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter1.Value);
                PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

                sOUTFechaSeleccion = paramterFechaSeleccion.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterFechaSeleccion.Value.ToString();
                sOUTFechaReclutamiento = paramterFechaReclutamiento.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterFechaReclutamiento.Value.ToString();

                if (r && sError.Trim().Length == 0 && PV_ERROR.Length == 0)
                {
                    if (sNombrePrimaria == "" || sLugarPrimaria == "" || sNombreSecundaria == "" || sLugarSecundaria == "") { }
                    else
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_GEN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_NOMBRE_INST", OracleDbType.NVarchar2)).Value = sNombrePrimaria;
                        myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_LUGAR", OracleDbType.NVarchar2)).Value = sLugarPrimaria;
                        myCMD.Parameters.Add(new OracleParameter("PD_PRIMARIA_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIniPrimaria).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("PD_PRIMARIA_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinPrimaria).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_OBSERVAC", OracleDbType.NVarchar2)).Value = sObservacionPrimaria;
                        myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_NOMBRE_INST", OracleDbType.NVarchar2)).Value = sNombreSecundaria;
                        myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_LUGAR", OracleDbType.NVarchar2)).Value = sLugarSecundaria;
                        myCMD.Parameters.Add(new OracleParameter("PD_SECUNDARIA_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIniSecundaria).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("PD_SECUNDARIA_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinSecundaria).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_TITULO", OracleDbType.NVarchar2)).Value = sTituloSecundaria;
                        myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_OBSERVAC", OracleDbType.NVarchar2)).Value = sObservacionSecundaria;

                        OracleParameter parameter122 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter122.Direction = ParameterDirection.Output;

                        OracleParameter parameter222 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter222.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter122.Value);
                        PV_ERROR = parameter222.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter222.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    //-------------------------ESTUDIOS SUPERIORES----------------------------------------------------------
                    if (dtSuperiores.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_SUP";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_TITULO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_RECONOCIDO_POR", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_REGISTRO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REGISTRO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_est_sup", OracleDbType.Decimal)).Value = "-1";

                        OracleParameter parameter3 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter3.Direction = ParameterDirection.Output;

                        OracleParameter parameter4 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter4.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter3.Value);
                        PV_ERROR = parameter4.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter4.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtSuperiores.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_SUP";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtSuperiores.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TITULO", OracleDbType.NVarchar2)).Value = dtSuperiores.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION", OracleDbType.NVarchar2)).Value = dtSuperiores.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtSuperiores.Rows[i][3].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtSuperiores.Rows[i][4].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = dtSuperiores.Rows[i][5].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_RECONOCIDO_POR", OracleDbType.NVarchar2)).Value = dtSuperiores.Rows[i][6].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_REGISTRO", OracleDbType.NVarchar2)).Value = dtSuperiores.Rows[i][7].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REGISTRO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtSuperiores.Rows[i][8].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtSuperiores.Rows[i][9].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_est_sup", OracleDbType.Decimal)).Value = dtSuperiores.Rows[i][10].ToString();

                            OracleParameter parameter3 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter3.Direction = ParameterDirection.Output;

                            OracleParameter parameter4 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter4.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter3.Value);
                            PV_ERROR = parameter4.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter4.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN ESTUDIOS SUPERIORES----------------------------------------------------------


                    //-------------------------CAPACITACIONES----------------------------------------------------------
                    for (int i = 0; i < dtCapacitaciones.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_GUARDA_CAPACITACIONES";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
                        myCMD.Parameters.Add(new OracleParameter("pn_id_capacitacion", OracleDbType.Decimal)).Value = dtCapacitaciones.Rows[i]["ID_CAPACITACION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2, 200)).Value = dtCapacitaciones.Rows[i]["INSTITUCION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tema_capacitacion", OracleDbType.NVarchar2, 200)).Value = dtCapacitaciones.Rows[i]["TEMA_CAPACITACION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_horas", OracleDbType.Decimal)).Value = dtCapacitaciones.Rows[i]["NUMERO_HORAS"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtCapacitaciones.Rows[i]["FECHA_INICIO"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtCapacitaciones.Rows[i]["FECHA_FIN"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = dtCapacitaciones.Rows[i]["OBSERVACIONES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = Pn_codigo_agencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = Pn_codigo_sucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

                        OracleParameter parameter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        parameter4.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_ERROR = parameter4.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter4.Value.ToString();
                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                    //-------------------------FIN CAPACITACIONES----------------------------------------------------------



                    //-------------------------ESTUDIOS ADICIONALES----------------------------------------------------------
                    if (dtAdicionales.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_ADI";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "0";
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ESTUDIO", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_TITULO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_HORAS", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_RECONOCIDO_POR", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_REGISTRO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REGISTRO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_PUNTOS", OracleDbType.Decimal)).Value = "1";


                        OracleParameter parameter5 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter5.Direction = ParameterDirection.Output;

                        OracleParameter parameter6 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter6.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter5.Value);
                        PV_ERROR = parameter6.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter6.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtAdicionales.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_ADI";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtAdicionales.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ESTUDIO", OracleDbType.Decimal)).Value = dtAdicionales.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TITULO", OracleDbType.NVarchar2)).Value = dtAdicionales.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION", OracleDbType.NVarchar2)).Value = dtAdicionales.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtAdicionales.Rows[i][4].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtAdicionales.Rows[i][5].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_HORAS", OracleDbType.Decimal)).Value = dtAdicionales.Rows[i][6].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = dtAdicionales.Rows[i][7].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_RECONOCIDO_POR", OracleDbType.NVarchar2)).Value = dtAdicionales.Rows[i][8].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_REGISTRO", OracleDbType.NVarchar2)).Value = dtAdicionales.Rows[i][9].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REGISTRO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtAdicionales.Rows[i][10].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtAdicionales.Rows[i][11].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_PUNTOS", OracleDbType.Decimal)).Value = dtAdicionales.Rows[i][12].ToString();


                            OracleParameter parameter5 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter5.Direction = ParameterDirection.Output;

                            OracleParameter parameter6 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter6.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter5.Value);
                            PV_ERROR = parameter6.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter6.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN ESTUDIOS ADICIONALES----------------------------------------------------------

                    //-------------------------HISTORIAL LABORAL----------------------------------------------------------
                    if (dtHistoLab.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_HISTOLAB";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_CONTACTO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INGRESO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_SALIDA", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PV_CARGO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO_SALIDA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";


                        OracleParameter parameter7 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter7.Direction = ParameterDirection.Output;

                        OracleParameter parameter8 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter8.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter7.Value);
                        PV_ERROR = parameter8.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter8.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtHistoLab.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_HISTOLAB";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_EMPRESA", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_CONTACTO", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_EMPRESA", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_EMPRESA", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_EMPRESA", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][4].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INGRESO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtHistoLab.Rows[i][5].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_SALIDA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtHistoLab.Rows[i][6].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_CARGO", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][7].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO_SALIDA", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][8].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtHistoLab.Rows[i][9].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtHistoLab.Rows[i][10].ToString();


                            OracleParameter parameter7 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter7.Direction = ParameterDirection.Output;

                            OracleParameter parameter8 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter8.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter7.Value);
                            PV_ERROR = parameter8.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter8.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN HISTORIAL LABORAL----------------------------------------------------------

                    //-------------------------REFERENCIAS PERSONALES----------------------------------------------------------
                    if (dtRefPersonales.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_REFPERSONAL";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PAT", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MAT", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_DOMICILIO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PARENTESCO", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TRABAJO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_TRAB", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";


                        OracleParameter parameter9 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter9.Direction = ParameterDirection.Output;

                        OracleParameter parameter10 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter10.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter9.Value);
                        PV_ERROR = parameter10.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter10.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtRefPersonales.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_REFPERSONAL";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PAT", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MAT", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_DOMICILIO", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][4].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][5].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PARENTESCO", OracleDbType.Decimal)).Value = dtRefPersonales.Rows[i][6].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TRABAJO", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][7].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_TRAB", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][8].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtRefPersonales.Rows[i][9].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtRefPersonales.Rows[i][10].ToString();


                            OracleParameter parameter9 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter9.Direction = ParameterDirection.Output;

                            OracleParameter parameter10 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter10.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter9.Value);
                            PV_ERROR = parameter10.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter10.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN REFERENCIAS PERSONALES----------------------------------------------------------

                    //-------------------------DATOS HIJOS----------------------------------------------------------
                    if (dtDatosHijos.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_DATOSHIJOS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PAT", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MAT", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_NACIMIENTO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_NACIMIENTO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";

                        OracleParameter parameter13 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter13.Direction = ParameterDirection.Output;

                        OracleParameter parameter14 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter14.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter13.Value);
                        PV_ERROR = parameter14.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter14.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtDatosHijos.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_DATOSHIJOS";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = dtDatosHijos.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PAT", OracleDbType.NVarchar2)).Value = dtDatosHijos.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MAT", OracleDbType.NVarchar2)).Value = dtDatosHijos.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = dtDatosHijos.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_NACIMIENTO", OracleDbType.NVarchar2)).Value = dtDatosHijos.Rows[i][4].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_NACIMIENTO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtDatosHijos.Rows[i][5].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtDatosHijos.Rows[i][6].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtDatosHijos.Rows[i][7].ToString();


                            OracleParameter parameter13 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter13.Direction = ParameterDirection.Output;

                            OracleParameter parameter14 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter14.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter13.Value);
                            PV_ERROR = parameter14.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter14.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN DATOS HIJOS----------------------------------------------------------

                    //-------------------------BIEN INMUEBLE----------------------------------------------------------
                    if (dtBienesInmuebles.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_BIENINM";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BIEN", OracleDbType.NVarchar2)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ADQUISICION", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REG_PROPIEDAD", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PV_NUM_PREDIO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_VALOR_DEL_BIEN", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_BIEN", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_CALLE_PRIN", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_CALLE_SECU", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMEROCASA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_SECTOR", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_BARRIO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_HIPOTECADO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_PRENDADO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";

                        OracleParameter parameter15 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter15.Direction = ParameterDirection.Output;

                        OracleParameter parameter16 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter16.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter15.Value);
                        PV_ERROR = parameter16.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter16.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtBienesInmuebles.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_BIENINM";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BIEN", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ADQUISICION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtBienesInmuebles.Rows[i][1].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REG_PROPIEDAD", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtBienesInmuebles.Rows[i][2].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_NUM_PREDIO", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_DEL_BIEN", OracleDbType.Decimal)).Value = dtBienesInmuebles.Rows[i][4].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_BIEN", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][5].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_CALLE_PRIN", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][6].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_CALLE_SECU", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][7].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMEROCASA", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][8].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_SECTOR", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][9].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_BARRIO", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][10].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_HIPOTECADO", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][11].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_PRENDADO", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][12].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtBienesInmuebles.Rows[i][13].ToString();


                            OracleParameter parameter15 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter15.Direction = ParameterDirection.Output;

                            OracleParameter parameter16 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter16.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter15.Value);
                            PV_ERROR = parameter16.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter16.Value.ToString();

                            if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN BIEN INMUEBLE----------------------------------------------------------

                    //-------------------------BIEN MUEBLE----------------------------------------------------------
                    if (dtBienesMuebles.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_BIENMUEB";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BIEN", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_PLACA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_ANIO_FABRICACION", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_MARCA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_VALOR_DEL_BIEN", OracleDbType.Decimal)).Value = "7";
                        myCMD.Parameters.Add(new OracleParameter("PV_PRENDADO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";

                        OracleParameter parameter17 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter17.Direction = ParameterDirection.Output;

                        OracleParameter parameter18 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter18.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter17.Value);
                        PV_ERROR = parameter18.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter18.Value.ToString();

                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtBienesMuebles.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_BIENMUEB";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BIEN", OracleDbType.NVarchar2)).Value = dtBienesMuebles.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_PLACA", OracleDbType.NVarchar2)).Value = dtBienesMuebles.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_ANIO_FABRICACION", OracleDbType.NVarchar2)).Value = dtBienesMuebles.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_MARCA", OracleDbType.NVarchar2)).Value = dtBienesMuebles.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_DEL_BIEN", OracleDbType.Decimal)).Value = dtBienesMuebles.Rows[i][4].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_PRENDADO", OracleDbType.NVarchar2)).Value = dtBienesMuebles.Rows[i][5].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtBienesMuebles.Rows[i][6].ToString();

                            OracleParameter parameter17 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter17.Direction = ParameterDirection.Output;

                            OracleParameter parameter18 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter18.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter17.Value);
                            PV_ERROR = parameter18.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter18.Value.ToString();

                            if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN BIEN MUEBLE----------------------------------------------------------

                    //-------------------------EFECTIVO----------------------------------------------------------
                    if (dtEfectivo.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_EFECTIVO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TIENE_EFEC", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_INST_FINANCIERA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_EFECTIVO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_CUENTA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CUENTA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INVERSION", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PN_TOTAL", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";


                        OracleParameter parameter19 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter19.Direction = ParameterDirection.Output;

                        OracleParameter parameter20 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter20.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter19.Value);
                        PV_ERROR = parameter20.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter20.Value.ToString();

                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtEfectivo.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_EFECTIVO";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TIENE_EFEC", OracleDbType.NVarchar2)).Value = dtEfectivo.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_INST_FINANCIERA", OracleDbType.NVarchar2)).Value = dtEfectivo.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_EFECTIVO", OracleDbType.NVarchar2)).Value = dtEfectivo.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_CUENTA", OracleDbType.NVarchar2)).Value = dtEfectivo.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CUENTA", OracleDbType.NVarchar2)).Value = dtEfectivo.Rows[i][4].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INVERSION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtEfectivo.Rows[i][5].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL", OracleDbType.Decimal)).Value = dtEfectivo.Rows[i][6].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtEfectivo.Rows[i][7].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtEfectivo.Rows[i][8].ToString();


                            OracleParameter parameter19 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter19.Direction = ParameterDirection.Output;

                            OracleParameter parameter20 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter20.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter19.Value);
                            PV_ERROR = parameter20.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter20.Value.ToString();

                            if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN EFECTIVO----------------------------------------------------------

                    //-------------------------PASIVOS----------------------------------------------------------
                    if (dtPasivos.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_PASIVOS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PASIVO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TIENE_PASIVO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_INST_MANT_PASIVO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_TOTAL", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";

                        OracleParameter parameter21 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter21.Direction = ParameterDirection.Output;

                        OracleParameter parameter23 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter23.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter21.Value);
                        PV_ERROR = parameter23.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter23.Value.ToString();

                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtPasivos.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_PASIVOS";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PASIVO", OracleDbType.NVarchar2)).Value = dtPasivos.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TIENE_PASIVO", OracleDbType.NVarchar2)).Value = dtPasivos.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_INST_MANT_PASIVO", OracleDbType.NVarchar2)).Value = dtPasivos.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL", OracleDbType.Decimal)).Value = dtPasivos.Rows[i][3].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtPasivos.Rows[i][4].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtPasivos.Rows[i][5].ToString();

                            OracleParameter parameter21 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter21.Direction = ParameterDirection.Output;

                            OracleParameter parameter23 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter23.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter21.Value);
                            PV_ERROR = parameter23.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter23.Value.ToString();

                            if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN PASIVOS----------------------------------------------------------

                    //-------------------------TARJETAS CREDITO----------------------------------------------------------
                    if (dtTarCred.Rows.Count <= 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_TARCRED";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                        myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION_FINAN", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_TARJETA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_TARJETA", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_EXPEDICION", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_VENCIMIENTO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                        myCMD.Parameters.Add(new OracleParameter("PN_CUPO_OTORGADO", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";

                        OracleParameter parameter31 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter31.Direction = ParameterDirection.Output;

                        OracleParameter parameter32 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter32.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter31.Value);
                        PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();

                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            //sPVError += "";
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        primeraVez = "S";
                        for (int i = 0; i < dtTarCred.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_TARCRED";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            if (i > 0)
                                primeraVez = "N";

                            myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                            myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                            myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION_FINAN", OracleDbType.NVarchar2)).Value = dtTarCred.Rows[i][0].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_TARJETA", OracleDbType.NVarchar2)).Value = dtTarCred.Rows[i][1].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_TARJETA", OracleDbType.NVarchar2)).Value = dtTarCred.Rows[i][2].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_EXPEDICION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtTarCred.Rows[i][3].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_VENCIMIENTO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtTarCred.Rows[i][4].ToString()).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PN_CUPO_OTORGADO", OracleDbType.Decimal)).Value = dtTarCred.Rows[i][5].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = dtTarCred.Rows[i][6].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = dtTarCred.Rows[i][7].ToString();

                            OracleParameter parameter31 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter31.Direction = ParameterDirection.Output;

                            OracleParameter parameter32 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter32.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter31.Value);
                            PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();

                            if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                            {
                                //sPVError += " en la Fila: " + (i + 1).ToString();
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    //-------------------------FIN TARJETAS CREDITO----------------------------------------------------------

                    for (int i = 0; i < dtMovPersonalCargo.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_MOV_PERSONAL_CARGO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("Pd_FecIni_act", OracleDbType.Date)).Value = dtMovPersonalCargo.Rows[i]["FECHA_INI_ACT"].ToString() != "" && dtMovPersonalCargo.Rows[i]["FECHA_INI_ACT"] != null ? new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtMovPersonalCargo.Rows[i]["FECHA_INI_ACT"].ToString()).ToString("dd/MM/yyyy"))) : OracleDate.Null;
                        myCMD.Parameters.Add(new OracleParameter("Pd_FecFin_act", OracleDbType.Date)).Value = dtMovPersonalCargo.Rows[i]["FECHA_FIN_ACT"].ToString() != "" && dtMovPersonalCargo.Rows[i]["FECHA_FIN_ACT"] != null ? new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtMovPersonalCargo.Rows[i]["FECHA_FIN_ACT"].ToString()).ToString("dd/MM/yyyy"))) : OracleDate.Null;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_cargo_act", OracleDbType.Decimal)).Value = dtMovPersonalCargo.Rows[i]["CODIGO_CARGO_ACT"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pd_FecIni_nue", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtMovPersonalCargo.Rows[i]["FECHA_INI_NUEVO"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pd_FecFin_nue", OracleDbType.Date)).Value = dtMovPersonalCargo.Rows[i]["FECHA_FIN_NUEVO"].ToString() != "" && dtMovPersonalCargo.Rows[i]["FECHA_FIN_NUEVO"] != null ? new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtMovPersonalCargo.Rows[i]["FECHA_FIN_NUEVO"].ToString()).ToString("dd/MM/yyyy"))) : OracleDate.Null;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_cargo_nue", OracleDbType.Decimal)).Value = dtMovPersonalCargo.Rows[i]["CODIGO_CARGO_NUE"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal_nue", OracleDbType.Decimal)).Value = dtMovPersonalCargo.Rows[i]["CODIGO_SUCURSAL_NUEVO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo_Trabajo", OracleDbType.Decimal)).Value = dtMovPersonalCargo.Rows[i]["CODIGO_GRUPO_DE_TRABAJO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Nivel_Jerarquico", OracleDbType.Decimal)).Value = dtMovPersonalCargo.Rows[i]["CODIGO_CARGO_NIVEL_JERAQUICO"].ToString();

                        OracleParameter parameter32 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        parameter32.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();
                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                    for (int i = 0; i < dtMovPersonalEncargo.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_MOV_PERSONAL_ENCARGO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("Pd_FecIni_enc", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtMovPersonalEncargo.Rows[i]["FECHA_INI_ENC"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pd_FecFin_enc", OracleDbType.Date)).Value = dtMovPersonalEncargo.Rows[i]["FECHA_FIN_ENC"].ToString() != "" && dtMovPersonalEncargo.Rows[i]["FECHA_FIN_ENC"] != null ? new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtMovPersonalEncargo.Rows[i]["FECHA_FIN_ENC"].ToString()).ToString("dd/MM/yyyy"))) : OracleDate.Null;//new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtMovPersonalEncargo.Rows[i]["FECHA_FIN_ENC"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_cargo_enc", OracleDbType.Decimal)).Value = dtMovPersonalEncargo.Rows[i]["CODIGO_CARGO_ENC"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado_encargo", OracleDbType.Decimal)).Value = dtMovPersonalEncargo.Rows[i]["CODIGO_EMP_ENC"].ToString() == "" ? null : dtMovPersonalEncargo.Rows[i]["CODIGO_EMP_ENC"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal_nue", OracleDbType.Decimal)).Value = dtMovPersonalEncargo.Rows[i]["CODIGO_SUCURSAL"].ToString();

                        OracleParameter parameter32 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        parameter32.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();
                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                    for (int i = 0; i < dtClimaLaboral.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_CLIMA_LABORAL";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("Pd_fecha_aplicacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtClimaLaboral.Rows[i]["FECHA_APLI_CLI_LAB"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pn_nota_obtenida", OracleDbType.Decimal)).Value = dtClimaLaboral.Rows[i]["NOTA_OBT_PEROSONA_PROC"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = dtClimaLaboral.Rows[i]["SUC_EVALUACIONES"].ToString();

                        OracleParameter parameter32 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        parameter32.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();
                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                    for (int i = 0; i < dtDesem.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_DESEMPENO_EMPLEADOS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("Pd_fecha_aplicacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtDesem.Rows[i]["FECHA_APLI_DESEM"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pn_nota_obtenida_evaluador", OracleDbType.Decimal)).Value = dtDesem.Rows[i]["NOTA_OBT_EVA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = dtDesem.Rows[i]["SUC_DESEM"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_nota_obtenida_general", OracleDbType.Decimal)).Value = dtDesem.Rows[i]["NOTA_GENERAL"].ToString();

                        OracleParameter parameter32 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        parameter32.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();
                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                    for (int i = 0; i < dtAmonestacion.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_AMONESTACIONES_EMPLEADO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("Pd_fecha_amonestacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtAmonestacion.Rows[i]["FECHA_AMONESTACION"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_Amonestacion", OracleDbType.Decimal)).Value = dtAmonestacion.Rows[i]["TIPO_DE_AMONESTACION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Motivo", OracleDbType.Varchar2)).Value = dtAmonestacion.Rows[i]["MOTIVO_DE_AMONESTACION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Porc_Amonestacion", OracleDbType.Decimal)).Value = dtAmonestacion.Rows[i]["PORCENTAJE_AMONESTACION"].ToString();

                        OracleParameter parameter32 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        parameter32.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();
                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                    if (actualizafechaEncargo == "S")
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_ACTUALIZA_FECHA_FIN_ENCARGO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                        myCMD.Parameters.Add(new OracleParameter("pn_empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin_encargo", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaActualizaEncargo).ToString("dd/MM/yyyy")));

                        OracleParameter parameterErrorActualizarFecha = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        parameterErrorActualizarFecha.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_ERROR = parameterErrorActualizarFecha.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterErrorActualizarFecha.Value.ToString();
                        if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                }//FIN CONDICION sERROR MANT_EMPLEADOS
                else
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }//FIN GRABAR
            else
            {//ELIMINAR
                //----------------------------------ESTUDIOS GENERALES-------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_GEN";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_NOMBRE_INST", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_LUGAR", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_PRIMARIA_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PD_PRIMARIA_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_OBSERVAC", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_NOMBRE_INST", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_LUGAR", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_SECUNDARIA_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PD_SECUNDARIA_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_TITULO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_OBSERVAC", OracleDbType.NVarchar2)).Value = "";

                OracleParameter parameter12 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter12.Direction = ParameterDirection.Output;

                OracleParameter parameter22 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter22.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter12.Value);
                PV_ERROR = parameter22.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter22.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //----------------------------------FIN ESTUDIOS GENERALES--------------------------------------------------

                //-------------------------ESTUDIOS SUPERIORES----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_SUP";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_TITULO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_RECONOCIDO_POR", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_REGISTRO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REGISTRO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_est_sup", OracleDbType.Decimal)).Value = "-1";

                OracleParameter parameter3 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter3.Direction = ParameterDirection.Output;

                OracleParameter parameter4 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter3.Value);
                PV_ERROR = parameter4.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter4.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //-------------------------FIN ESTUDIOS SUPERIORES----------------------------------------------------------

                //-------------------------ESTUDIOS ADICIONALES----------------------------------------------------------                
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_ESTUDIOS_ADI";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ESTUDIO", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_TITULO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_HORAS", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_RECONOCIDO_POR", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_REGISTRO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REGISTRO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_PUNTOS", OracleDbType.Decimal)).Value = "1";


                OracleParameter parameter5 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter5.Direction = ParameterDirection.Output;

                OracleParameter parameter6 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter6.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter5.Value);
                PV_ERROR = parameter6.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter6.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                // ----------------------------------FIN ESTUDIOS ADICIONALES -------------------------------------------------------------------------

                //-------------------------HISTORIAL LABORAL----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_HISTOLAB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_CONTACTO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_EMPRESA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INGRESO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_SALIDA", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_CARGO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO_SALIDA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";


                OracleParameter parameter7 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter7.Direction = ParameterDirection.Output;

                OracleParameter parameter8 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter8.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter7.Value);
                PV_ERROR = parameter8.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter8.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //------------------------------------FIN HISTORIAL LABORAL----------------------------------------------------
                //-------------------------REFERENCIAS PERSONALES----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_REFPERSONAL";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PAT", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MAT", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_DOMICILIO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PARENTESCO", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TRABAJO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_TRAB", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";


                OracleParameter parameter9 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter9.Direction = ParameterDirection.Output;

                OracleParameter parameter10 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter10.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter9.Value);
                PV_ERROR = parameter10.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter10.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //---------------------------------------FIN REFERENCIAS PERSONALES-------------------------------------------------
                //-------------------------DATOS HIJOS----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_DATOSHIJOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PAT", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MAT", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_NACIMIENTO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_NACIMIENTO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";

                OracleParameter parameter13 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter13.Direction = ParameterDirection.Output;

                OracleParameter parameter14 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter14.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter13.Value);
                PV_ERROR = parameter14.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter14.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //----------------------------------------FIN DATOS HIJOS---------------------------------------------------------------
                //-------------------------BIEN INMUEBLE----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_BIENINM";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BIEN", OracleDbType.NVarchar2)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ADQUISICION", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_REG_PROPIEDAD", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PV_NUM_PREDIO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_VALOR_DEL_BIEN", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_BIEN", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_CALLE_PRIN", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_CALLE_SECU", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NUMEROCASA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_SECTOR", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_BARRIO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_HIPOTECADO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_PRENDADO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";

                OracleParameter parameter15 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter15.Direction = ParameterDirection.Output;

                OracleParameter parameter16 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter16.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter15.Value);
                PV_ERROR = parameter16.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter16.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //----------------------------------FIN BIENES INMUEBLES----------------------------------------------------

                //-------------------------BIEN MUEBLE----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_BIENMUEB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BIEN", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_PLACA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_ANIO_FABRICACION", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_MARCA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_VALOR_DEL_BIEN", OracleDbType.Decimal)).Value = "7";
                myCMD.Parameters.Add(new OracleParameter("PV_PRENDADO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";

                OracleParameter parameter17 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter17.Direction = ParameterDirection.Output;

                OracleParameter parameter18 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter18.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter17.Value);
                PV_ERROR = parameter18.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter18.Value.ToString();

                if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //-------------------------------------------FIN BIENES MUEBLES-----------------------------------------                

                //-------------------------EFECTIVO----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_EFECTIVO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TIENE_EFEC", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_INST_FINANCIERA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_EFECTIVO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_CUENTA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CUENTA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INVERSION", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";


                OracleParameter parameter19 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter19.Direction = ParameterDirection.Output;

                OracleParameter parameter20 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter20.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter19.Value);
                PV_ERROR = parameter20.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter20.Value.ToString();

                if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //-------------------------------------FIN EFECTIVO-----------------------------------------------------                

                //-------------------------PASIVOS-----------------------------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_PASIVOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PASIVO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_TIENE_PASIVO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_INST_MANT_PASIVO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";

                OracleParameter parameter21 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter21.Direction = ParameterDirection.Output;

                OracleParameter parameter23 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter23.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter21.Value);
                PV_ERROR = parameter23.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter23.Value.ToString();

                if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //--------------------------FIN PASIVOS------------------------------------------------------------------                

                //-------------------------TARJETAS CREDITO----------------------------------------------------------
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_TARCRED";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("sAccion", OracleDbType.NVarchar2)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Ln_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("PV_INSTITUCION_FINAN", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_TARJETA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_TARJETA", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_EXPEDICION", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_VENCIMIENTO", OracleDbType.Date)).Value = new OracleDate(DateTime.Today);
                myCMD.Parameters.Add(new OracleParameter("PN_CUPO_OTORGADO", OracleDbType.Decimal)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_ID", OracleDbType.Decimal)).Value = "1";

                OracleParameter parameter31 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter31.Direction = ParameterDirection.Output;

                OracleParameter parameter32 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter32.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter31.Value);
                PV_ERROR = parameter32.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter32.Value.ToString();

                if (!r || PV_ERROR.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    //sPVError += "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //-----------------------------FIN TARJETAS CREDITO------------------------------------------------------

                //----------------------------------- ELIMINAR DATOS DE TABLA PADRE: NOMINA_EMPLEADOS---------------------------          
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;

                myCMD.CommandText = "PK_NOMINAS.P_MANT_EMPLEADOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pd_mcli_fecha_hora_sis", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_mcli_fecha_hora_sis).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = Pn_codigo_sucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = Pn_codigo_agencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_referencia", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_referencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = Pn_codigo_socio;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_estado", OracleDbType.Decimal)).Value = Pn_codigo_estado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_identificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = Pv_numero_identificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellido_pat", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellido_pat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellido_mat", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellido_mat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_nombres;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_estado_civil", OracleDbType.Decimal)).Value = Pn_codigo_estado_civil;
                myCMD.Parameters.Add(new OracleParameter("Pv_genero", OracleDbType.NVarchar2, 200)).Value = Pv_genero;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_profesion", OracleDbType.Decimal)).Value = Pn_codigo_profesion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_instruccion", OracleDbType.Decimal)).Value = Pn_codigo_instruccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugnaci", OracleDbType.NVarchar2, 200)).Value = Pv_lugnaci;
                myCMD.Parameters.Add(new OracleParameter("Pv_nacionalidad", OracleDbType.NVarchar2, 200)).Value = Pv_nacionalidad;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecnaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecnaci).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_tipo_empleado", OracleDbType.Decimal)).Value = Pn_tipo_empleado;
                myCMD.Parameters.Add(new OracleParameter("Pv_dep_codigo", OracleDbType.NVarchar2)).Value = Pv_dep_codigo;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_cargo", OracleDbType.Decimal)).Value = Pn_codigo_cargo;
                myCMD.Parameters.Add(new OracleParameter("Pn_sueldo", OracleDbType.Decimal)).Value = Pn_sueldo;
                myCMD.Parameters.Add(new OracleParameter("Pn_base_iess", OracleDbType.Decimal)).Value = Pn_base_iess;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_sangre", OracleDbType.NVarchar2, 5)).Value = Pv_tipo_sangre;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_ingreso).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_salida", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_salida).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_motivo_salida", OracleDbType.NVarchar2, 200)).Value = Pv_motivo_salida;
                myCMD.Parameters.Add(new OracleParameter("Pv_aporta_iess", OracleDbType.NVarchar2, 5)).Value = Pv_aporta_iess;
                myCMD.Parameters.Add(new OracleParameter("Pn_porc_aporte_iess", OracleDbType.Decimal)).Value = Pn_porc_aporte_iess;
                myCMD.Parameters.Add(new OracleParameter("Pn_mcli_nucleo_familiar", OracleDbType.Decimal)).Value = Pn_mcli_nucleo_familiar;
                myCMD.Parameters.Add(new OracleParameter("Pn_mcli_cargas_fami", OracleDbType.Decimal)).Value = Pn_mcli_cargas_fami;

                myCMD.Parameters.Add(new OracleParameter("Pv_habilidades_especiales", OracleDbType.NVarchar2, 2)).Value = Pv_habilidades_especiales;
                myCMD.Parameters.Add(new OracleParameter("Pv_hab_especial_sustituto", OracleDbType.NVarchar2, 10)).Value = Pv_hab_especial_sustituto;
                myCMD.Parameters.Add(new OracleParameter("Pv_hab_especial_discapacidad", OracleDbType.NVarchar2, 10)).Value = Pv_hab_especial_discapacidad;

                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_observac", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_observac;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicio_vive", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_inicio_vive).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_residencia", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_residencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo", OracleDbType.NVarchar2, 5)).Value = Pv_tipo_tiempo;
                myCMD.Parameters.Add(new OracleParameter("Pn_tiempo_residencia", OracleDbType.Decimal)).Value = Pn_tiempo_residencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_dir", OracleDbType.NVarchar2, 200)).Value = Pv_lugar_dir;
                myCMD.Parameters.Add(new OracleParameter("Pv_calle_prin", OracleDbType.NVarchar2, 200)).Value = Pv_calle_prin;
                myCMD.Parameters.Add(new OracleParameter("Pv_calle_secu", OracleDbType.NVarchar2, 200)).Value = Pv_calle_secu;
                myCMD.Parameters.Add(new OracleParameter("Pv_numerocasa", OracleDbType.NVarchar2, 200)).Value = Pv_numerocasa;
                myCMD.Parameters.Add(new OracleParameter("Pv_sector", OracleDbType.NVarchar2, 200)).Value = Pv_sector;
                myCMD.Parameters.Add(new OracleParameter("Pv_barrio", OracleDbType.NVarchar2, 200)).Value = Pv_barrio;
                myCMD.Parameters.Add(new OracleParameter("Pv_referencia", OracleDbType.NVarchar2, 200)).Value = Pv_referencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_conv", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_conv;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_cel1", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_cel1;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_cel2", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_cel2;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = Pv_email;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lat", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_lat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_long", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_long;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identif_cony", OracleDbType.NVarchar2, 50)).Value = Pv_codigo_identif_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_id_cony", OracleDbType.NVarchar2, 20)).Value = Pv_numero_id_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_genero_cony", OracleDbType.NVarchar2, 5)).Value = Pv_genero_cony;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_profes_cony", OracleDbType.Decimal)).Value = Pn_codigo_profes_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_ocup_cony", OracleDbType.NVarchar2, 50)).Value = Pv_codigo_ocup_cony;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_instruc_cony", OracleDbType.Decimal)).Value = Pn_codigo_instruc_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lugnaci_cony", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_lugnaci_cony;
                myCMD.Parameters.Add(new OracleParameter("Pd_mcli_fecnaci_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_mcli_fecnaci_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres_cony", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_nombres_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellidos_cony", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellidos_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_trabaja_cony", OracleDbType.NVarchar2, 5)).Value = Pv_trabaja_cony;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ini_trab_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_ini_trab_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_fin_trab_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_fin_trab_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_trabajo_cony", OracleDbType.NVarchar2, 200)).Value = Pv_lugar_trabajo_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_cargo_cony", OracleDbType.NVarchar2, 200)).Value = Pv_cargo_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_sep_bienes_cony", OracleDbType.NVarchar2, 5)).Value = Pv_sep_bienes_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_liquida_soc_conyu", OracleDbType.NVarchar2, 5)).Value = Pv_liquida_soc_conyu;
                myCMD.Parameters.Add(new OracleParameter("Pn_ingresos_conyuge", OracleDbType.Decimal)).Value = (Decimal.TryParse(Pn_ingresos_conyuge, out sDecimal) ? sDecimal : 0);

                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_discapacidad", OracleDbType.NVarchar2, 200)).Value = Pv_tipo_discapacidad;

                myCMD.Parameters.Add(new OracleParameter("pn_Porcentaje_Discapacidad", OracleDbType.Decimal)).Value = pn_Porcentaje_Discapacidad;
                myCMD.Parameters.Add(new OracleParameter("pv_Nombre_Sustituto", OracleDbType.NVarchar2, 200)).Value = pv_Nombre_Sustituto;
                myCMD.Parameters.Add(new OracleParameter("pv_Id_Sustituto", OracleDbType.NVarchar2, 200)).Value = pv_Id_Sustituto;

                myCMD.Parameters.Add(new OracleParameter("Pv_nro_carnet_conadis", OracleDbType.NVarchar2, 30)).Value = Pv_nro_carnet_conadis;
                myCMD.Parameters.Add(new OracleParameter("Pn_tipo_propidad_vive", OracleDbType.Decimal)).Value = Pn_tipo_propidad_vive;

                OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter1.Direction = ParameterDirection.Output;

                OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter2.Direction = ParameterDirection.Output;
                /*myCMD.CommandText = "sisgem.p_mant_empleados";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = "ELIMINAR";
                myCMD.Parameters.Add(new OracleParameter("Pd_mcli_fecha_hora_sis", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_mcli_fecha_hora_sis).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = Pn_codigo_usuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = Pn_codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = Pn_codigo_sucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = Pn_codigo_agencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = Pn_codigo_empleado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_referencia", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_referencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = Pn_codigo_socio;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_estado", OracleDbType.Decimal)).Value = Pn_codigo_estado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_identificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = Pv_numero_identificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellido_pat", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellido_pat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellido_mat", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellido_mat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_nombres;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_estado_civil", OracleDbType.Decimal)).Value = Pn_codigo_estado_civil;
                myCMD.Parameters.Add(new OracleParameter("Pv_genero", OracleDbType.NVarchar2, 200)).Value = Pv_genero;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_profesion", OracleDbType.Decimal)).Value = Pn_codigo_profesion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_instruccion", OracleDbType.Decimal)).Value = Pn_codigo_instruccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugnaci", OracleDbType.NVarchar2, 200)).Value = Pv_lugnaci;
                myCMD.Parameters.Add(new OracleParameter("Pv_nacionalidad", OracleDbType.NVarchar2, 200)).Value = Pv_nacionalidad;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecnaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecnaci).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_tipo_empleado", OracleDbType.Decimal)).Value = Pn_tipo_empleado;
                myCMD.Parameters.Add(new OracleParameter("Pv_dep_codigo", OracleDbType.NVarchar2,200)).Value = Pv_dep_codigo;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_cargo", OracleDbType.Decimal)).Value = Pn_codigo_cargo;
                myCMD.Parameters.Add(new OracleParameter("Pn_sueldo", OracleDbType.Decimal)).Value = Pn_sueldo;
                myCMD.Parameters.Add(new OracleParameter("Pn_base_iess", OracleDbType.Decimal)).Value = Pn_base_iess;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_sangre", OracleDbType.NVarchar2, 5)).Value = Pv_tipo_sangre;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_ingreso).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_salida", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_salida).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_motivo_salida", OracleDbType.NVarchar2, 200)).Value = Pv_motivo_salida;
                myCMD.Parameters.Add(new OracleParameter("Pv_aporta_iess", OracleDbType.NVarchar2, 5)).Value = Pv_aporta_iess;
                myCMD.Parameters.Add(new OracleParameter("Pn_porc_aporte_iess", OracleDbType.Decimal)).Value = Pn_porc_aporte_iess;
                myCMD.Parameters.Add(new OracleParameter("Pn_mcli_nucleo_familiar", OracleDbType.Decimal)).Value = Pn_mcli_nucleo_familiar;
                myCMD.Parameters.Add(new OracleParameter("Pn_mcli_cargas_fami", OracleDbType.Decimal)).Value = Pn_mcli_cargas_fami;
                myCMD.Parameters.Add(new OracleParameter("Pv_habilidades_especiales", OracleDbType.NVarchar2, 2)).Value = Pv_habilidades_especiales;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_observac", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_observac;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicio_vive", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_inicio_vive).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_residencia", OracleDbType.NVarchar2, 200)).Value = Pv_codigo_residencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo", OracleDbType.NVarchar2, 5)).Value = Pv_tipo_tiempo;
                myCMD.Parameters.Add(new OracleParameter("Pn_tiempo_residencia", OracleDbType.Decimal)).Value = Pn_tiempo_residencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_dir", OracleDbType.NVarchar2, 200)).Value = Pv_lugar_dir;
                myCMD.Parameters.Add(new OracleParameter("Pv_calle_prin", OracleDbType.NVarchar2, 200)).Value = Pv_calle_prin;
                myCMD.Parameters.Add(new OracleParameter("Pv_calle_secu", OracleDbType.NVarchar2, 200)).Value = Pv_calle_secu;
                myCMD.Parameters.Add(new OracleParameter("Pv_numerocasa", OracleDbType.NVarchar2, 200)).Value = Pv_numerocasa;
                myCMD.Parameters.Add(new OracleParameter("Pv_sector", OracleDbType.NVarchar2, 200)).Value = Pv_sector;
                myCMD.Parameters.Add(new OracleParameter("Pv_barrio", OracleDbType.NVarchar2, 200)).Value = Pv_barrio;
                myCMD.Parameters.Add(new OracleParameter("Pv_referencia", OracleDbType.NVarchar2, 200)).Value = Pv_referencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_conv", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_conv;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_cel1", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_cel1;
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_cel2", OracleDbType.NVarchar2, 20)).Value = Pv_telefono_cel2;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = Pv_email;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lat", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_lat;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_long", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_long;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identif_cony", OracleDbType.NVarchar2, 50)).Value = Pv_codigo_identif_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_id_cony", OracleDbType.NVarchar2, 20)).Value = Pv_numero_id_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_genero_cony", OracleDbType.NVarchar2, 5)).Value = Pv_genero_cony;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_profes_cony", OracleDbType.Decimal)).Value = Pn_codigo_profes_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_ocup_cony", OracleDbType.NVarchar2, 50)).Value = Pv_codigo_ocup_cony;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_instruc_cony", OracleDbType.Decimal)).Value = Pn_codigo_instruc_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lugnaci_cony", OracleDbType.NVarchar2, 50)).Value = Pv_mcli_lugnaci_cony;
                myCMD.Parameters.Add(new OracleParameter("Pd_mcli_fecnaci_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_mcli_fecnaci_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres_cony", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_nombres_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellidos_cony", OracleDbType.NVarchar2, 200)).Value = Pv_mcli_apellidos_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_trabaja_cony", OracleDbType.NVarchar2, 5)).Value = Pv_trabaja_cony;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ini_trab_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_ini_trab_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_fin_trab_cony", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(Pd_fecha_fin_trab_cony).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_trabajo_cony", OracleDbType.NVarchar2, 200)).Value = Pv_lugar_trabajo_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_cargo_cony", OracleDbType.NVarchar2, 200)).Value = Pv_cargo_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_sep_bienes_cony", OracleDbType.NVarchar2, 5)).Value = Pv_sep_bienes_cony;
                myCMD.Parameters.Add(new OracleParameter("Pv_liquida_soc_conyu", OracleDbType.NVarchar2, 5)).Value = Pv_liquida_soc_conyu;
                myCMD.Parameters.Add(new OracleParameter("Pn_ingresos_conyuge", OracleDbType.Decimal)).Value = (Decimal.TryParse(Pn_ingresos_conyuge, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_discapacidad", OracleDbType.NVarchar2, 200)).Value = Pv_tipo_discapacidad;
                myCMD.Parameters.Add(new OracleParameter("Pv_nro_carnet_conadis", OracleDbType.NVarchar2, 30)).Value = Pv_nro_carnet_conadis;
                myCMD.Parameters.Add(new OracleParameter("Pn_tipo_propidad_vive", OracleDbType.Decimal)).Value = Pn_tipo_propidad_vive;

                OracleParameter parameter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
                parameter1.Direction = ParameterDirection.Output;

                OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                parameter2.Direction = ParameterDirection.Output;*/

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter1.Value);
                PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //-----------------------------------FIN ELIMINAR DATOS TABLA PADRE: NOMINA_EMPLEADOS---------------------------
            }//FIN ELIMINAR

            myTrans.Commit();
            cn.Close();

            return r;
        }//FIN P_MANT_EMPLEADOS

        //Tipos ROLES
        public DataSet ListarTiposRoles(string sEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_TIPOS_ROLES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_empresa", OracleDbType.Decimal)).Value = sEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet SCL_TIPOS_DE_ROLES(string sCodEmpresa, out string sTipoRol, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_SCL_TIPO_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("pn_empresa", OracleDbType.Decimal).Value = sCodEmpresa;

            OracleParameter parameter2 = myCMD.Parameters.Add("pn_Tipo_Rol", OracleDbType.Decimal);
            parameter2.Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);
            sTipoRol = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet ListarPeriodicidad(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_PERIODICIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("pn_empresa", OracleDbType.Decimal).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_PERIODICIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean mant_tipos_de_rol(string sAccion, string sTipoRol, string sDescripcion, string sPeriodicidad, string sFechaRol,
                                        string sUsuario, string sEmpresa, out string PV_MENSAJE, out string PV_ERROR, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_MANT_TIPOS_DE_ROLES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_TIPO_ROL", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PERIODICIDAD", OracleDbType.NVarchar2, 200)).Value = sPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ULTIMO_ROL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sEmpresa;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_MENSAJE = Convert.ToString(parameter1.Value);
            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        //TIPO EMPLEADOS
        public DataSet SCL_TIPO_EMPLEADOS(string sCodEmpresa, out string sTipoEmpleado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_SCL_TIPOS_EMPLEADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("pn_empresa", OracleDbType.Decimal).Value = sCodEmpresa;

            OracleParameter parameter2 = myCMD.Parameters.Add("PN_TIPO_EMPLEADO", OracleDbType.Decimal);
            parameter2.Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sTipoEmpleado = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public Boolean mant_tipos_de_empleados(string sAccion, string sTipoEmpleado, string sDescripcion, string sUsuario,
                                                string sEmpresa, out string PV_MENSAJE, out string PV_ERROR, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_MANT_TIPOS_DE_EMPLEADOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_TIPO_EMPLEADO", OracleDbType.Decimal)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sEmpresa;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_MENSAJE = Convert.ToString(parameter1.Value);
            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }


        //NOMINAS RUBROS
        public DataSet SCL_RUBRO(string sCodEmpresa, out string sCodigoRubro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_SCL_CODIGO_RUBRO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("pn_empresa", OracleDbType.Decimal).Value = sCodEmpresa;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pn_RUB_CODIGO", OracleDbType.Decimal);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            sCodigoRubro = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();
            return dt;
        }
        public DataSet P_LST_RUBROS(string sRUBCODIGO, string sCodigoEmpresa, string sOpcion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_RUB_CODIGO", OracleDbType.Decimal)).Value = sRUBCODIGO; //Convert.ToDecimal(sRUBCODIGO);
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 200)).Value = sOpcion;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet P_LST_FORMULAS_RUBROS(string sRubCod, string sEmpCod, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_FORMULAS_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCod;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpCod;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet P_LST_CONDICIONES_RUBROS(string sRubCod, string sEmpCod, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_CONDICIONES_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCod;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpCod;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean mant_formulas_rubros(string sPrimeraVez, string sRubCodigo, string sFormOrden, string sFormOperador1, string sFormTipoDato,
            string sFormNombreDato, string sFormNombreCampo, string sFormOperador2, string sCodEmp, out string sPVMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "\"sisgem\".\"P_MANT_FORMULAS_RUBROS\"";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = sPrimeraVez;
            myCMD.Parameters.Add(new OracleParameter("PN_RUB_CODIGO", OracleDbType.Decimal)).Value = sRubCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_FORM_ORDEN", OracleDbType.Decimal)).Value = sFormOrden;
            myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR1", OracleDbType.NVarchar2)).Value = sFormOperador1;
            myCMD.Parameters.Add(new OracleParameter("PV_FORM_TIPO_DATO", OracleDbType.NVarchar2)).Value = sFormTipoDato;
            myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_DATO", OracleDbType.NVarchar2)).Value = sFormNombreDato;
            myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_CAMPO", OracleDbType.NVarchar2)).Value = sFormNombreCampo;
            myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR2", OracleDbType.NVarchar2)).Value = sFormOperador2;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVMensaje = Convert.ToString(parameter1.Value);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        public Boolean mant_condiciones_rubros(string sPrimeraVez, string sRubCodigo, string sCondOrden, string sCondOperador1, string sCondTipoDato1,
            string sCondNombreDato1, string sCondNombreCampo1, string sCondOperador2, string sCondTipoDato2, string sCondNombreDato2, string sCondNombreCampo2,
            string sCodEmp, out string sPVMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "\"sisgem\".\"P_MANT_CONDICIONES_RUBROS\"";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = sPrimeraVez;
            myCMD.Parameters.Add(new OracleParameter("PN_RUB_CODIGO", OracleDbType.Decimal)).Value = sRubCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_COND_ORDEN", OracleDbType.Decimal)).Value = sCondOrden;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_OPERADOR1", OracleDbType.NVarchar2)).Value = sCondOperador1;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_TIPO_DATO1", OracleDbType.NVarchar2)).Value = sCondTipoDato1;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_NOMBRE_DATO1", OracleDbType.NVarchar2)).Value = sCondNombreDato1;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_NOMBRE_CAMPO1", OracleDbType.NVarchar2)).Value = sCondNombreCampo1;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_OPERADOR2", OracleDbType.NVarchar2)).Value = sCondOperador2;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_TIPO_DATO2", OracleDbType.NVarchar2)).Value = sCondTipoDato2;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_NOMBRE_DATO2", OracleDbType.NVarchar2)).Value = sCondNombreDato2;
            myCMD.Parameters.Add(new OracleParameter("PV_COND_NOMBRE_CAMPO2", OracleDbType.NVarchar2)).Value = sCondNombreCampo2;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVMensaje = Convert.ToString(parameter1.Value);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        ////////////////////////////////TABLAS COMUNES///////////////////////////////////////////////////////////////////

        public DataSet P_LST_Tablas_Comunes(string sParametro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_TABLAS_COMUNES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Parametro", OracleDbType.Decimal)).Value = sParametro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean P_MANT_TABLAS_COMUNES(string sAccion, string sCodigoUsuario, string sCodTabla, string sDescTabla, string sCodCampo,
            string sDescCampo, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_MANT_TABLAS_COMUNES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TABLA", OracleDbType.Decimal)).Value = sCodTabla;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION_TABLA", OracleDbType.NVarchar2)).Value = sDescTabla;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CAMPO", OracleDbType.Decimal)).Value = sCodCampo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION_CAMPO", OracleDbType.NVarchar2)).Value = sDescCampo;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(parameter1.Value);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        public Boolean GRABAR_ELIMINAR_ESTUDIOS_GEN(string sAccion, string sUsuario, string sEmpleado, string sEmpresa, string sNombrePrimaria,
            string sLugarPrimaria, string sFechaIniPrimaria, string sFechaFinPrimaria, string sObservacionPrimaria, string sNombreSecundaria,
            string sLugarSecundaria, string sFechaIniSecundaria, string sFechaFinSecundaria, string sTituloSecundaria, string sObservacionSecundaria,
            out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "\"sisgem\".\"P_MANT_ESTUDIOS_GEN\"";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = sEmpleado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_NOMBRE_INST", OracleDbType.NVarchar2)).Value = sNombrePrimaria;
            myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_LUGAR", OracleDbType.NVarchar2)).Value = sLugarPrimaria;
            myCMD.Parameters.Add(new OracleParameter("PD_PRIMARIA_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIniPrimaria).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_PRIMARIA_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinPrimaria).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_PRIMARIA_OBSERVAC", OracleDbType.NVarchar2)).Value = sObservacionPrimaria;
            myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_NOMBRE_INST", OracleDbType.NVarchar2)).Value = sNombreSecundaria;
            myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_LUGAR", OracleDbType.NVarchar2)).Value = sLugarSecundaria;
            myCMD.Parameters.Add(new OracleParameter("PD_SECUNDARIA_FECHA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIniSecundaria).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_SECUNDARIA_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinSecundaria).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_TITULO", OracleDbType.NVarchar2)).Value = sTituloSecundaria;
            myCMD.Parameters.Add(new OracleParameter("PV_SECUNDARIA_OBSERVAC", OracleDbType.NVarchar2)).Value = sObservacionSecundaria;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(parameter1.Value);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        public DataSet P_LST_ESTUDIOS_GEN(string sEmpleado, string sEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_ESTUDIOS_GEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPLEADO", OracleDbType.Decimal)).Value = sEmpleado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //***28/07/2017**
        //***Nominas/mantEmpleados.aspx
        public Boolean EliminarEmpleados(string sCodigoEmpleado, string sCodigoEmpresa, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.p_eliminar_empleado";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(parameter1.Value);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }

        /*********************************************************MANTENIMIENTO RUBROS*******************************************************/

        public Boolean mant_rubros(string sAccion, string sCodigoUsuario, string sRubCodigo, string sDescripcion, string sAbreviado,
                                                string sTipo, string sIESS, string sIngresaValor, string sTieneFormula,
                                                string sCuentaContable, string sDebitoCredito, string sCuentaPresupuesto,
                                                string sImpuestoRenta, string sCodEmpresa,
                                                out string PV_MENSAJE, out string PV_ERROR, out string sError,


                                                DataTable dtFormulas,
                                                string pv_primera_vez,
                                                DataTable dtCondiciones,
                                                string sRubroSumatoria)
        {
            bool r = true;
            PV_ERROR = ""; PV_MENSAJE = ""; sError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            if (sAccion == "GRABAR")
            {
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_RUBROS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_abreviado", OracleDbType.NVarchar2)).Value = sAbreviado;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_tipo", OracleDbType.NVarchar2)).Value = sTipo;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_iess", OracleDbType.Decimal)).Value = sIESS;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_ingresa_valor", OracleDbType.Decimal)).Value = sIngresaValor;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_tiene_formula", OracleDbType.Decimal)).Value = sTieneFormula;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_cuenta_contable", OracleDbType.NVarchar2)).Value = sCuentaContable;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_debito_credito", OracleDbType.NVarchar2)).Value = sDebitoCredito;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_cuenta_presupuesto", OracleDbType.NVarchar2)).Value = sCuentaPresupuesto;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_impuesto_renta", OracleDbType.Decimal)).Value = sImpuestoRenta;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pv_rub_sumatoria", OracleDbType.NVarchar2, 10)).Value = sRubroSumatoria;

                OracleParameter parameter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter1.Direction = ParameterDirection.Output;

                OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter1.Value);
                PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    if (sTieneFormula == "1")
                    {
                        //*****************************************FORMULAS***********************************************************//

                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_FORMULAS_RUBROS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("PN_RUB_CODIGO", OracleDbType.Decimal)).Value = sRubCodigo;
                        myCMD.Parameters.Add(new OracleParameter("PN_FORM_ORDEN", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR1", OracleDbType.NVarchar2, 400)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_TIPO_DATO", OracleDbType.NVarchar2, 400)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_DATO", OracleDbType.NVarchar2, 400)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_CAMPO", OracleDbType.NVarchar2, 400)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR2", OracleDbType.NVarchar2, 400)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                        OracleParameter parameter11 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter11.Direction = ParameterDirection.Output;

                        OracleParameter parameter12 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter12.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter11.Value);
                        PV_ERROR = parameter12.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter12.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        for (int i = 0; i < dtFormulas.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_FORMULAS_RUBROS";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 2;
                            myCMD.Parameters.Add(new OracleParameter("PN_RUB_CODIGO", OracleDbType.Decimal)).Value = sRubCodigo;
                            myCMD.Parameters.Add(new OracleParameter("PN_FORM_ORDEN", OracleDbType.Decimal)).Value = dtFormulas.Rows[i]["FORM_ORDEN"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR1", OracleDbType.NVarchar2, 400)).Value = dtFormulas.Rows[i]["FORM_OPERADOR1"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_FORM_TIPO_DATO", OracleDbType.NVarchar2, 400)).Value = dtFormulas.Rows[i]["FORM_TIPO_DATO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_DATO", OracleDbType.NVarchar2, 400)).Value = dtFormulas.Rows[i]["FORM_NOMBRE_DATO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_CAMPO", OracleDbType.NVarchar2, 400)).Value = dtFormulas.Rows[i]["FORM_NOMBRE_CAMPO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR2", OracleDbType.NVarchar2, 400)).Value = dtFormulas.Rows[i]["FORM_OPERADOR2"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                            OracleParameter parameter91 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter91.Direction = ParameterDirection.Output;

                            OracleParameter parameter92 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter92.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter91.Value);
                            PV_ERROR = parameter92.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter92.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }



                        //*************************************FIN FORMULAS***********************************************************//

                        //*****************************************CONDICIONES***********************************************************//

                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_CONDICIONES_RUBROS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
                        myCMD.Parameters.Add(new OracleParameter("pn_cond_orden", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_operador1", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_operador1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato1", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_tipo_dato1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato1", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_nombre_dato1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo1", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_nombre_campo1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_operador2", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_operador2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato2", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_tipo_dato2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato2", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_nombre_dato2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo2", OracleDbType.NVarchar2)).Value = ".";//dtCondiciones.Rows[0]["cond_nombre_campo2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                        OracleParameter parameter21 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter21.Direction = ParameterDirection.Output;

                        OracleParameter parameter22 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter22.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter21.Value);
                        PV_ERROR = parameter22.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter22.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        for (int j = 0; j < dtCondiciones.Rows.Count; j++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_NOMINAS.P_MANT_CONDICIONES_RUBROS";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 2;
                            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
                            myCMD.Parameters.Add(new OracleParameter("pn_cond_orden", OracleDbType.Decimal)).Value = dtCondiciones.Rows[j]["cond_orden"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_operador1", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_operador1"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato1", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_tipo_dato1"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato1", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_nombre_dato1"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo1", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_nombre_campo1"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_operador2", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_operador2"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato2", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_tipo_dato2"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato2", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_nombre_dato2"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo2", OracleDbType.NVarchar2)).Value = dtCondiciones.Rows[j]["cond_nombre_campo2"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                            OracleParameter parameter123 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            parameter123.Direction = ParameterDirection.Output;

                            OracleParameter parameter223 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            parameter223.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            PV_MENSAJE = Convert.ToString(parameter123.Value);
                            PV_ERROR = parameter223.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter223.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        //*************************************FIN CONDICIONES***********************************************************//
                    }
                    else
                    {
                        //NO TIENE FORMULA


                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_FORMULAS_RUBROS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("PN_RUB_CODIGO", OracleDbType.Decimal)).Value = sRubCodigo;
                        myCMD.Parameters.Add(new OracleParameter("PN_FORM_ORDEN", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR1", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_TIPO_DATO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_DATO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_CAMPO", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR2", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                        OracleParameter parameter71 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter71.Direction = ParameterDirection.Output;

                        OracleParameter parameter72 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter72.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter71.Value);
                        PV_ERROR = parameter72.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter72.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        //--------------------------------------------------------------------------


                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_NOMINAS.P_MANT_CONDICIONES_RUBROS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
                        myCMD.Parameters.Add(new OracleParameter("pn_cond_orden", OracleDbType.Decimal)).Value = 1;
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_operador1", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato1", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato1", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo1", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_operador2", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato2", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato2", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo2", OracleDbType.NVarchar2)).Value = "";
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                        OracleParameter parameter81 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        parameter81.Direction = ParameterDirection.Output;

                        OracleParameter parameter82 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        parameter82.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        PV_MENSAJE = Convert.ToString(parameter81.Value);
                        PV_ERROR = parameter82.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter82.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        myTrans.Commit();
                        cn.Close();
                        return r;
                    }
                }
            }
            else
            {
                //ELIMINAR RUBROS

                sAccion = "ELIMINAR";

                //Eliminar Formulas
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_FORMULAS_RUBROS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("PN_RUB_CODIGO", OracleDbType.Decimal)).Value = sRubCodigo;
                myCMD.Parameters.Add(new OracleParameter("PN_FORM_ORDEN", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR1", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_FORM_TIPO_DATO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_DATO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_FORM_NOMBRE_CAMPO", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_FORM_OPERADOR2", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                OracleParameter parameter41 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter41.Direction = ParameterDirection.Output;

                OracleParameter parameter42 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter42.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter41.Value);
                PV_ERROR = parameter42.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter42.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //ELIMINAR CONDICIONES


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_CONDICIONES_RUBROS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
                myCMD.Parameters.Add(new OracleParameter("pn_cond_orden", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("pv_cond_operador1", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato1", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato1", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo1", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pv_cond_operador2", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pv_cond_tipo_dato2", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_dato2", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pv_cond_nombre_campo2", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

                OracleParameter parameter51 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter51.Direction = ParameterDirection.Output;

                OracleParameter parameter52 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter52.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter51.Value);
                PV_ERROR = parameter52.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter52.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //ELIMINAR RUBROS

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_RUBROS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_abreviado", OracleDbType.NVarchar2)).Value = sAbreviado;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_tipo", OracleDbType.NVarchar2)).Value = sTipo;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_iess", OracleDbType.Decimal)).Value = sIESS;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_ingresa_valor", OracleDbType.Decimal)).Value = sIngresaValor;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_tiene_formula", OracleDbType.Decimal)).Value = sTieneFormula;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_cuenta_contable", OracleDbType.NVarchar2)).Value = sCuentaContable;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_debito_credito", OracleDbType.NVarchar2)).Value = sDebitoCredito;
                myCMD.Parameters.Add(new OracleParameter("Pv_rub_cuenta_presupuesto", OracleDbType.NVarchar2)).Value = sCuentaPresupuesto;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_impuesto_renta", OracleDbType.Decimal)).Value = sImpuestoRenta;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pv_rub_sumatoria", OracleDbType.NVarchar2, 10)).Value = sRubroSumatoria;

                OracleParameter parameter61 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                parameter61.Direction = ParameterDirection.Output;

                OracleParameter parameter62 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                parameter62.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                PV_MENSAJE = Convert.ToString(parameter61.Value);
                PV_ERROR = parameter62.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter62.Value.ToString();

                if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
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

        /*******************************************************FIN MANTENIMIENTO RUBRO******************************************************/


        //***15/08/2017
        //******~/Nomina/DefTipEmpleadoPorTipRol.aspx
        public Boolean GuardarDefincionTipEmpPorRol(string sTipoRol, string sTipoEmpleado, string sCodigoUsuario, string sCodigoEmpresa,
                                                    string sSolicitud, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GRABA_TIP_ROL_X_TIPO_EMP";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 10)).Value = sSolicitud;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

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

        //***15/08/2017
        //******~/Nomina/DefTipEmpleadoPorTipRol.aspx
        public DataSet ListaEmplPorTipoRol(string sTipoRol, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_TIPO_ROL_X_TIPO_EMP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }

        //***15/08/2017
        //******~/Nomina/NomDetRubTipoRol.aspx
        public Boolean GuardarNomDetalleRubTipRol(string sTipoRol, string sRubCodigo, string sOrdenCalculo, string sImprime,
                                                    string sOrdenImprime, string sCodigoEmpresa, string sCodigoUsuario, string sCodigoTerminal,
                                                    string sSolicitud, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GRAB_NOM_DET_RUB_TIP_ROL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_orden_calculo", OracleDbType.Decimal)).Value = sOrdenCalculo;
            myCMD.Parameters.Add(new OracleParameter("pv_imprime", OracleDbType.NVarchar2, 10)).Value = sImprime;
            myCMD.Parameters.Add(new OracleParameter("pn_orden_imprime", OracleDbType.Decimal)).Value = sOrdenImprime;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_teminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 10)).Value = sSolicitud;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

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

        //***15/08/2017
        //******~/Nomina/NomDetRubTipoRol.aspx
        public DataSet ListaNomDetalleRubTip(string sTipoRol, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_NOM_DETALLE_RUB_TIP_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }

        //Ingreso Rubros Rol Pagos

        public DataSet ListarTiposRolEmp(string sTipoRol, string sEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_TIPO_ROL_EMPL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarRubrosXTipoRol(string sTipoRol, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_CONSULTA_RUBROS_TIPO_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_cons_datos_rubros_rol(string pn_codigo_empresa, string pn_tipo_empleado, string pn_tipo_rol, string pn_rub_codigo, string pd_fecha_ult_rol, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_CONS_DATOS_RUBROS_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = pn_codigo_empresa;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = pn_tipo_empleado;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = pn_tipo_rol;
            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = pn_rub_codigo;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ult_rol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(pd_fecha_ult_rol).ToString()));

            myCMD.Parameters.Add("c_ingresa_valores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_consulta_valores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean p_graba_rubros_rol(string pn_tipo_rol, string pn_rub_codigo, string pn_codigo_empleado, string pn_valor,
                                          string pd_fecha, string pn_codigo_usuario, string pv_terminal, string pn_codigo_empresa,
                                          string pv_observaciones, string pn_codigo_secuencia, string pn_numero_linea, string sCodigoCredito,
                                          out string pv_error, out string pv_mensaje, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GRABA_RUBROS_ROL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = pn_tipo_rol;
            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = pn_rub_codigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = pn_codigo_empleado;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = pn_valor;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(pd_fecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = pn_codigo_usuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = pv_terminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = pn_codigo_empresa;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = pv_observaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_secuencia", OracleDbType.Decimal)).Value = pn_codigo_secuencia;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_linea", OracleDbType.Decimal)).Value = pn_numero_linea;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_credito", OracleDbType.Decimal)).Value = (Decimal.TryParse(sCodigoCredito, out sDecimal) ? sDecimal : 0);

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_mensaje = Convert.ToString(parameter2.Value);
            pv_error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
            //return DevolverDatasetFunciones(myCMD, out sError);
        }

        public DataSet p_cons_det_rubros_rol(string pn_codigo_empresa, string pn_codigo_empleado, string pn_tipo_empleado,
                                            string pn_tipo_rol, string pn_rub_codigo, string pd_fecha_ult_rol, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_CONS_DET_RUBROS_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = pn_codigo_empresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = pn_codigo_empleado;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = pn_tipo_empleado;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = pn_tipo_rol;
            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = pn_rub_codigo;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ult_rol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(pd_fecha_ult_rol).ToString()));

            myCMD.Parameters.Add("c_det_rubros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean p_modifica_rubros_rol(string pv_opcion, string pn_codigo_ingreso, string pn_codigo_fila, string pn_valor,
                                                    string pd_fecha, string pv_observaciones, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_MODIFICA_RUBROS_ROL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2)).Value = pv_opcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ingreso", OracleDbType.Decimal)).Value = pn_codigo_ingreso;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_fila", OracleDbType.Decimal)).Value = pn_codigo_fila;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = pn_valor;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(pd_fecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = pv_observaciones;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public DataSet p_cons_det_rubros_ingre(string pn_cod_ingreso, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_CONS_DET_RUBROS_INGRE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_ingreso", OracleDbType.Decimal)).Value = pn_cod_ingreso;

            myCMD.Parameters.Add("c_error", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean p_borrar_detalle_ingre(string sCodigoUsuario, string pn_cod_ingreso, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_BORRAR_DETALLE_INGRE";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_ingreso", OracleDbType.Decimal)).Value = pn_cod_ingreso;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public Boolean ActualizaFechaSalida(string sCodigoEmpleado, string sFechaSalido, string sMotivo, string sSolicitud,
                                            string codigoUsuario, string codigoSucursal, out string sMensaje, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_ACTUALIZA_FECHA_SALIDA_EMP";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_salida", OracleDbType.NVarchar2, 10)).Value = sFechaSalido;
            myCMD.Parameters.Add(new OracleParameter("pv_motivo_salida", OracleDbType.NVarchar2, 5000)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 10)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //***10/11/2017
        //******~/Nomina/NomDetRubTipoRol.aspx
        public DataSet OrdenDetalleRubros(string sTipoRol, string sCodigoEmpresa, string sOrden, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_ORDEN_DET_RUB_TIP_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_orden", OracleDbType.NVarchar2, 200)).Value = sOrden;

            myCMD.Parameters.Add("c_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }

        //***10/11/2017
        //******~/Nomina/BuscaRibrosNomina.aspx
        public DataSet ListaRubros(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_BUSCA_RUBROS_INGRESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }


        public Boolean GuardarRubrosEspeciales(string sCodigoEmpresa, string sCodigoEmpleado, string sRubCodigo, string sRubTipopago,
                                              string sRubFormula, string sSolicitud, out string sMensaje, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GRABA_RUBROS_ESPECIALES_EMPL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pn_rub_codigo", OracleDbType.Decimal)).Value = sRubCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_rub_tipo_pago", OracleDbType.NVarchar2, 200)).Value = sRubTipopago;
            myCMD.Parameters.Add(new OracleParameter("pv_rub_formula", OracleDbType.NVarchar2, 200)).Value = sRubFormula;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public Boolean GenerarRol(string sTipoRol, string sTipoEmpleado, string sFechaRol, string sTerminal,
                                     string sCodigoUsuario, string sCodigoEmpresa, out string sMensaje, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GENERA_ROL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_rol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //****17/11/2017**
        //****Nomina/Creditos.aspx
        public Boolean GuardarCredito(string sCodigoCreditoInput, string sCodigoEmpleado, string sFechaCredito, string sMontoSolicitado,
                                      string sPlazoMeses, string sPeriodicidad, string sObservaciones, string sCodigoUsuario, string sCodigoEmpresa,
                                      string sCodigoSucursal, string sCodigoTernimal, string sEstadoCredito, string sSolicitud, DataSet dtDetalle,
                                      out string sCodigoCreditoOutput, out string sMensaje, out string pv_error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GRABA_CREDITOS_EMPLEADOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterCodigoCred = myCMD.Parameters.Add("pn_codigo_credito", OracleDbType.Decimal);
            paramterCodigoCred.Direction = ParameterDirection.InputOutput;
            paramterCodigoCred.Value = (Decimal.TryParse(sCodigoCreditoInput, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_credito", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCredito).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_monto_solicitado", OracleDbType.Decimal)).Value = sMontoSolicitado;
            myCMD.Parameters.Add(new OracleParameter("pn_plazo_meses", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("pv_periodicidad", OracleDbType.NVarchar2, 5)).Value = sPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 100)).Value = sCodigoTernimal;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_credito", OracleDbType.NVarchar2, 5)).Value = sEstadoCredito;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 10)).Value = sSolicitud;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoCreditoOutput = paramterCodigoCred.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoCred.Value.ToString();
            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (r && sError.Trim().Length == 0 && pv_error.Length == 0)
            {
                if (sSolicitud == "GRABAR")
                {
                    for (int i = 0; i < dtDetalle.Tables["Tablas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "\"sisgem\".\"p_graba_nomina_tablas_cred\"";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_credito", OracleDbType.Decimal)).Value = sCodigoCreditoOutput;
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_cuotas", OracleDbType.Decimal)).Value = dtDetalle.Tables["Tablas"].Rows[i]["pn_numero_cuotas"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_vence", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtDetalle.Tables["Tablas"].Rows[i]["pd_fecha_vence"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("pn_capital", OracleDbType.Decimal)).Value = dtDetalle.Tables["Tablas"].Rows[i]["pn_capital"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_interes", OracleDbType.Decimal)).Value = dtDetalle.Tables["Tablas"].Rows[i]["pn_interes"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dtDetalle.Tables["Tablas"].Rows[i]["pn_total"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["Tablas"].Rows[i]["pv_estado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTernimal;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        pv_error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                        if (!r || pv_error.Length != 0 || sError.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }

            myTrans1.Commit();
            cn.Close();
            return r;

        }

        //***20/11/2017
        //******~/Nomina/Creditos.aspx
        public DataSet GeneraTablas(string sCodigoPeridicidad, string sMontoSolicitado, string sNumeroCuotas, string sFechaVence, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("\"sisgem\".\"p_genera_tablas_creditos\"", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_periodicidad", OracleDbType.NVarchar2, 200)).Value = sCodigoPeridicidad;
            myCMD.Parameters.Add(new OracleParameter("pn_monto_solicitado", OracleDbType.Decimal)).Value = sMontoSolicitado;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_cuotas", OracleDbType.Decimal)).Value = sNumeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vence", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVence).ToString("dd/MM/yyyy"))); ;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }

        //***20/11/2017
        //******~/Nomina/BuscarCreditos.aspx
        public DataSet BuscarCreditos(string sFiltro, string sCodigoEmpresa, string sFechaInicial, string sFechaFinal, string sTipoBusqueda,
                                      out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_BUSCA_CREDITOS_EMP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_busca_cred", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_busca_cred_det", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }


        //***20/11/2017
        //***Nomina/ImprimriROL.aspx
        public Boolean ImprimirROL(string sTipoRol, string sTipoEmpleado, string sFechaRol, string sCodigoUsuario, string sCodigoTerminal,
                                   string sCodigoEmpresa, string sObservaciones, out string sNombreTablROL, out string sMensaje, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_IMPRIME_ROL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_rol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;

            OracleParameter parameterNomTablaROL = myCMD.Parameters.Add("pv_nombre_tabla_rol", OracleDbType.NVarchar2, 5000);
            parameterNomTablaROL.Direction = ParameterDirection.Output;


            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();
            sNombreTablROL = parameterNomTablaROL.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterNomTablaROL.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //***21/11/2017
        //***Nomina/ImprimriROL.aspx
        public DataSet RecuperaROLImprimir(string sTipoRol, string sTipoEmpleado, string sFechaRol, string sTipo, string sCodigoUsuario,
                                           string sTerminal, string sCodigoEmpresa, string sObservaciones, string sNombreTablaRol,
                                           string sCodigoEmpleadoInicial, string sCodigoEmpleadoFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_MUESTRA_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_rol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_tabla_rol", OracleDbType.NVarchar2, 200)).Value = sNombreTablaRol;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado_ini", OracleDbType.Decimal)).Value = sCodigoEmpleadoInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado_fin", OracleDbType.Decimal)).Value = sCodigoEmpleadoFinal;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_rol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            return d;
        }

        //***22/12/2017
        //***Nomina/GenerarRol.aspx
        public Boolean CargarPrestamosEmpleado(string sTipoRol, string sTipoEmpleado, string sFechaRol, string sCodigoTerminal, string sCodigoUsuario,
                                               string sCodigoEmpresa, out string sMensaje, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.CARGA_PRESTAMOS_EMPL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_rol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //***22/12/2017
        //***Nomina/GenerarRol.aspx
        public string VerificaCargaPrestamoCarga(string sTipoRol, string sTipoEmpleado, string sFechaRol, string sTerminal, string sCodigoUsuario, string sCodigoEmpresa,
                                    out string sExiste, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.VERIFICA_CARGA_PREST_EMPL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_empleado", OracleDbType.Decimal)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_rol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterExiste = myCMD.Parameters.Add("pn_existe", OracleDbType.Decimal);
            paramterExiste.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 250);
            paramterError.Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            sExiste = paramterExiste.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterExiste.Value.ToString();

            return sPv_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

        }

        //***22/12/2017
        //***Nomina/Creditos.aspx
        public Boolean ActualizaPagosCredito(string sCodigoTerminal, string sCodigoUsuario, string sCodigoEmpresa,
                                             out string sMensaje, out string pv_error, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "sisgem.actualiza_pagos_credito";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_err", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        /*Procedimientos adicionales*/
        public DataSet ListaProfesiones(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.F_FAC_CLIENTES_LST_NIV_INSTRUC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_INSTRUCCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }

        public DataSet ValidaCedulaRuc(string sNumCedula, out string sHabilitado, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_VALIDA_CEDULA_RUC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_CedulaRuc", OracleDbType.NVarchar2)).Value = sNumCedula;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Habilitado", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.InputOutput;
            //paramter1.Value = sHabilitado;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            sHabilitado = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return d;
        }

        public DataSet CargarDatosLugares(string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.F_GEN_LUGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add("C_LUGARES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public string ValidaFecha(string sNumFecha, string sFechaIni, string sFechaFinal, out string sMensajeError)
        {
            DateTime date;
            sMensajeError = "";

            if (sNumFecha == "1")
            {
                if (sFechaIni.Length != 0)
                {
                    if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                    {
                        sMensajeError = "La fecha ingresada no tiene el formato correcto...(dd/MM/yyyy)<br>Verificar la Informacion";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar la Fecha...";
                }
            }
            else
            {
                if (sFechaIni.Length != 0 && sFechaFinal.Length != 0)
                {
                    if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) || !DateTime.TryParseExact(sFechaFinal, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                    {
                        sMensajeError = "Una de las fecha no tiene el formato correcto...(dd/MM/yyyy)<br>Verificar la Informacion";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar las Fechas...";
                }
            }
            return sMensajeError;
        }

        public DataSet BuscaCargos(string sFiltro, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_BUSCA_CARGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cargos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet RecuperaDatosSocio(string sCodigoSocio, string sCodigoEmpresa, out string sMensajeria, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_RECUPERA_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_BUSCA_CLIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CERT_VOTACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_VINCULADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CELULAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CARGAS_FAM", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_PRIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_SECU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RED_RELACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_BANCARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_PERSONALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_COMERCIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DAT_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIR_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOCIOS_VINCULA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOC_BENEFICIARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RELACION_EXT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sMensajeria = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }

        public DataSet ListarTiposAnticipo(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_TIPOS_ANTICIPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return ds;
        }

        public bool MantenimientoAnticipos(
                string PV_ACCION,
                string pn_numero_solicitud,
                string pn_codigo_usuario,
                string pn_codigo_empresa,
                string pn_codigo_sucursal,
                string pn_codigo_agencia,
                string pn_codigo_empleado,
                string pv_estado,
                string pn_codigo_anticipo,
                string pn_valor_anticipo,
                string pv_solicitud_observaciones,
                string pv_aprobacion_observaciones,
                out string pv_error,
                out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_MANT_SOLICITUD_ANTICIPO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = pn_numero_solicitud;
            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 10)).Value = PV_ACCION;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = pn_codigo_usuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = pn_codigo_empresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = pn_codigo_sucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = pn_codigo_agencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = pn_codigo_empleado;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 1)).Value = pv_estado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_anticipo", OracleDbType.Decimal)).Value = pn_codigo_anticipo;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_anticipo", OracleDbType.Decimal)).Value = pn_valor_anticipo;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud_observaciones", OracleDbType.NVarchar2)).Value = pv_solicitud_observaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_aprobacion_observaciones", OracleDbType.NVarchar2)).Value = pv_aprobacion_observaciones;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public bool GrabarAutorizacionAnticipos(string pn_numero_solicitud, string pn_codigo_usuario, string pn_codigo_empresa, string pn_codigo_sucursal,
                                              string pn_codigo_empleado, string pv_estado_autoriza, string pv_aprobacion_observaciones, string pn_valor_autorizado,
                                              string sMaquina, out string pv_error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_AUTORIZACION_ANTICIPO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = pn_numero_solicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = pn_codigo_usuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = pn_codigo_empresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = pn_codigo_sucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = pn_codigo_empleado;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_autoriza", OracleDbType.NVarchar2, 1)).Value = pv_estado_autoriza;
            myCMD.Parameters.Add(new OracleParameter("pv_aprobacion_observaciones", OracleDbType.NVarchar2)).Value = pv_aprobacion_observaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_autorizado", OracleDbType.Decimal)).Value = pn_valor_autorizado;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sMaquina;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public DataSet ListarAnticipos(string filtro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_ANTICIPOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = filtro;
            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return ds;
        }

        public DataSet ListarAnticiposAutorizados(string fechaInicio, string fechaFin, string estado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_ANTICIPOS_AUTORIZADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(fechaInicio).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(fechaFin).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, (1))).Value = estado;
            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return ds;
        }

        //***06/06/2019
        //**********************Nominas/CargaMasivaRubros.aspx
        public Boolean GuardarRubros(string sCodigoEmpresa, string sTipoRol, string sCodigoUsuario, string sNombreMaquina, string sSecuencia, string sAccion, DataTable dt, out string sPVError, out string sError)
        {
            sPVError = "";
            sError = "";
            int sNumeroLinea = 1;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_CARGA_RUBROS_MANUALES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_tipo_rol", OracleDbType.Decimal)).Value = sTipoRol;
                myCMD.Parameters.Add(new OracleParameter("Pn_rub_codigo", OracleDbType.Decimal)).Value = dt.Rows[i]["C2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = dt.Rows[i]["C3"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = dt.Rows[i]["C4"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["C1"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2, 500)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_secuencia", OracleDbType.Decimal)).Value = sSecuencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_linea", OracleDbType.Decimal)).Value = sNumeroLinea;
                myCMD.Parameters.Add(new OracleParameter("Pn_accion", OracleDbType.NVarchar2, 100)).Value = sAccion;

                OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                parameterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                sNumeroLinea++;
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }

        //****07/06/2019
        //****Nomina/CargaMasivaRubros.aspx
        public DataSet ListaCargasRubros(string sCodigoEmpresa, string sCodigoTipoRol, string sFechaUltimoRol, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_RUBROS_CARGADOS_MANUAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_rol", OracleDbType.Decimal)).Value = sCodigoTipoRol;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ult_rol", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(sFechaUltimoRol).ToString("dd/MM/yyyy"));

            myCMD.Parameters.Add("c_rubros_cargados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }

        //****12/06/2019
        //****Nomina/CargaMasivaRubros.aspx
        public DataSet ListaRubrosDetalle(string sCodigoIngreso, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_DETALLE_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ingreso", OracleDbType.Decimal)).Value = sCodigoIngreso;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }

        //---SOLICITUD PERMISOS
        //---25/06/2019
        //---Nomina/SolicitudPermisos.aspx
        public DataSet TipoPermisos(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_TIPOS_PERMISOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }

        //---25/06/2019
        //---Nomina/SolicitudPermisos.aspx
        public bool GuardarSolicitudPermisos(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoSolicitudInput, string sCodigoEmpleado,
                                             string sCodigoPermiso, string sFechaInicial, string sFechaFinal, string sHoraInicial, string sHoraFinal,
                                             string sAdjuntaDocumento, string sObservaciones, string sAccion, out string sCodigoSolicitudOutPut, out string pv_error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_SOLICITUD_PERMISOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigoSoli = myCMD.Parameters.Add("Pn_codigo_solicitud", OracleDbType.Decimal);
            paramterCodigoSoli.Direction = ParameterDirection.InputOutput;
            paramterCodigoSoli.Value = (Decimal.TryParse(sCodigoSolicitudInput, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Permiso", OracleDbType.Decimal)).Value = sCodigoPermiso;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIni", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFin", OracleDbType.Date)).Value = Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")); ;
            myCMD.Parameters.Add(new OracleParameter("Pv_HoraIni", OracleDbType.NVarchar2)).Value = sHoraInicial;
            myCMD.Parameters.Add(new OracleParameter("Pv_HoraFin", OracleDbType.NVarchar2)).Value = sHoraFinal;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_AdjuntaDocumento", OracleDbType.NVarchar2)).Value = sAdjuntaDocumento;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoSolicitudOutPut = paramterCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoSoli.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //---26/06/2019
        //---Nomina/SolicitudPermisos.aspx
        public DataSet BuscaPermisosEmpleados(string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_PERMISOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }

        public bool GuardarSolicitudVacaciones(string sCodigoEmpresa, string sCodigoUsuario, string sNumeroSolicitud, string sCodigoEmpleado, string sCodigoCargo,
                                               string sFechaIni, string sFechaFin, string sDiasSolicita, string sFechaSolicitud, string sDiasAnticipadas, string sObservaciones,
                                               string sAccion, out string pv_error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_SOLICITUD_VACACIONES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_cargo", OracleDbType.Decimal)).Value = sCodigoCargo;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_Dias_Solicita", OracleDbType.Decimal)).Value = sDiasSolicita;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Solicitud", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaSolicitud).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_AnticipaVacaciones", OracleDbType.NVarchar2)).Value = sDiasAnticipadas;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public DataSet ListarSolictudesPendientes(string sCodigoEmpresa, string sCodigoUsuario, out string pv_error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_AUT_VAC_PEND", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("c_autoriza_vacaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            pv_error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public Boolean AutorizarSolicitudVacaciones(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sError = "";
            sPV_Error = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_GRABA_AUT_VACACIONES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Solicitud", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_Codigo_Solicitud"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_codigo_empleado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Dias_Solicita", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_Dias_Solicita"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado_Diligencia", OracleDbType.NVarchar2, 1)).Value = dt.Rows[i]["Pv_Estado_Diligencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado_Reem", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_codigo_empleado_Reem"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_Observaciones"].ToString();

                myCMD.Parameters.Add("c_autoriza_vacaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (sError.Trim().Length != 0)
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

        //***25/07/2019
        //*****Nomina/SolicitudAnticipos.aspx
        public DataSet DatosEmpleado(string sCodigoUsuario, out string pv_error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_DATOS_EMPLEADO_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            pv_error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //***25/07/2019
        //*****Nomina/mantEmp.aspx
        public DataSet CuentasEmpleado(string sCodigoEmpresa, string sCodigoSocio, out string pv_error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_CUENTAS_AHORRO_EMPL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_LST_CTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            pv_error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ListaEmpleadoVacaciones(string sCodigoEmpresa, string sCodigoEmpleado, out string pv_error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_EMPLEADOS_VACACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            pv_error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--14/08/2019
        //--Nominas/mantEmp.aspx
        public DataSet ListaOficinaLabora(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_OFICINA_LABORA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_empleados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_sucursales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--15/08/2019
        //--Nominas/ListaPermisosEmpleados.aspx
        public DataSet ListaPermisosEmpleados(string sCodigoEmpresa, string sCodigoEmpleado, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_PERMISO_EMPLEADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--15/08/2019
        //--Nominas/ListaPermisosEmpleados.aspx
        public DataSet ListaPermisosTodos(string sCodigoEmpresa, string sFechaInicial, string sFechaFinal, string sSinDocumento, string sTipoBusqueda, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_PERMISOS_TODOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecfin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Sin_Documento", OracleDbType.NVarchar2)).Value = sSinDocumento;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoBusqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--15/08/2019
        //--Consultas vaciones aprobadas
        public DataSet ListaEmpleadoVacacionesAuto(string sCodigoEmpresa, string sCodigoUsuario, out string pv_error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_VACACIONES_AUTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("c_vacaciones_autorizadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            pv_error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--16/08/2019
        //--Nomina/NomProcesoEncargoFunciones.apsx
        public DataSet ListaEmpleados(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_EMPLEADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_busca_emp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***20/08/2019
        //***Nomina/NomProcesoEncargoFunciones.aspx
        public bool GuardarEncargoFunciones(string sCodigoEmpresa, string sCodigoUsuario, string sNumeroSolicitudInput, string sCodigoEmpleado,
                                            string sCodigoEmpleadoEncargado, string sFechaIni, string sFechaFin, string sMotivoObservaciones,
                                            string sAccion, out string sNumeroSolicitudOut, out string pv_error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_SOLICITUD_ENCARGO_FUNCIONES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigoSoli = myCMD.Parameters.Add("Pn_codigo_solicitud", OracleDbType.Decimal);
            paramterCodigoSoli.Direction = ParameterDirection.InputOutput;
            paramterCodigoSoli.Value = (Decimal.TryParse(sNumeroSolicitudInput, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado_Enc", OracleDbType.Decimal)).Value = sCodigoEmpleadoEncargado;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Mot_Observaciones", OracleDbType.NVarchar2)).Value = sMotivoObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroSolicitudOut = paramterCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoSoli.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //--16/08/2019
        //--Nomina/NomProcesoEncargoFunciones.apsx
        public DataSet ListaEncargoFunciones(string sCodigoEmpresa, string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_ENCARGOS_FUNC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy"))); ;

            myCMD.Parameters.Add("c_busca_emp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--28/08/2019
        //--Nomina/IngresoSolicitudVacaciones.apsx
        public DataSet ListaSolicitudesEmpleado(string sCodigoEmpleado, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_SOLOCITUDES_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_solicitudes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //***28/08/2019
        //***Nomina/NomTIpoPermisos.aspx
        public bool GuardarTipoPermisos(string sAccion, string sNombrePermiso, string sAdjuntaDocumento, string sCodigoPermisoInput,
                                        out string sCodigoPermisoOut, out string pv_error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GUARDA_TIPO_PERMISOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_permiso_descripcion", OracleDbType.NVarchar2)).Value = sNombrePermiso;
            myCMD.Parameters.Add(new OracleParameter("pv_adjunta_documento", OracleDbType.NVarchar2)).Value = sAdjuntaDocumento;

            OracleParameter paramterCodigoPermiso = myCMD.Parameters.Add("pn_nom_codigo_permiso", OracleDbType.Decimal);
            paramterCodigoPermiso.Direction = ParameterDirection.InputOutput;
            paramterCodigoPermiso.Value = (Decimal.TryParse(sCodigoPermisoInput, out sDecimal) ? sDecimal : -1);

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoPermisoOut = paramterCodigoPermiso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoPermiso.Value.ToString();
            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //--28/08/2019
        //--Nomina/NomTIpoPermisos.apsx
        public DataSet ListaTipoPermisos(string sTipoBusqueda, string sFiltro, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_TIPO_PERMISOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_tipo_permisos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //***19/09/2019
        //***Nomina/ContabilizacionPagos.aspx
        public bool ContabilizarRol(string sCodigoEmpresa, string sFechaRol, string sTipoRol, string sCodigoUsuario, out string pv_error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_CONTABILIZA_ROL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaRol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoRol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //***02/01/2020
        //***Nomina/ContabilizacionPagos.aspx
        public bool ContabilizarRolProvision(string sCodigoEmpresa, string sFechaRol, string sTipoRol, string sCodigoUsuario, out string pv_error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_CONTABILIZA_ROL_PROVISION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaRol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoRol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        //***09/10/2019
        //***Nomina/CalculoPagoUtilidades.aspx
        public DataSet ListarPeriodos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTAR_PERIODOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_LISTARPERIODOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //***09/10/2019
        //***Nomina/CalculoPagoUtilidades.aspx
        public Boolean CalculoUtilidades(string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_CALCULO_UTILIDADES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }

            myTrans1.Rollback();
            cn.Close();
            return r;
        }

        //***09/10/2019
        //***Nomina/CalculoPagoUtilidades.aspx
        public Boolean AcreditarCuentas(string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_ACREDITA_CUENTAS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }

            myTrans1.Rollback();
            cn.Close();
            return r;
        }

        //***08/10/2019
        //***Nomina/LiquidacionEmpleados.aspx
        public DataSet CalculoLiquidacion(string sCodigoEmpresa, string sCodigoEmpleado, string sTipoLiquidacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_CALCULO_LIQUIDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_Liquidacion", OracleDbType.Decimal)).Value = sTipoLiquidacion;

            myCMD.Parameters.Add("C_CalculoLiquidacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //***08/10/2019
        //***Nomina/LiquidacionEmpleados.aspx
        public Boolean GrabarLiquidacion(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoLiquidacionIn, out string sCodigoLiquidacionOut, string sCodigoEmpleado,
            string sTipoLiquidacion, string sRemuneracionMensual, string sDecimoTercerSueldo, string sDecimoCuartoSueldo, string sVacacionesNoGozadas, string sOtrosIngresos,
            string sDescuentos, string sBonificacion, string sValorDespidoIntempestivo, string sFechaLiquidacion, string sObservaciones, string sAccion, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_GRABA_LIQUIDACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameterCodigoLiquidacion = myCMD.Parameters.Add("Pn_codigo_Liquidacion", OracleDbType.Decimal);
            parameterCodigoLiquidacion.Direction = ParameterDirection.InputOutput;
            parameterCodigoLiquidacion.Value = Convert.ToDecimal(sCodigoLiquidacionIn);

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_Liquidacion", OracleDbType.Decimal)).Value = sTipoLiquidacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_RemuneracionMensual", OracleDbType.Decimal)).Value = sRemuneracionMensual;
            myCMD.Parameters.Add(new OracleParameter("Pn_DecimoTercerSueldo", OracleDbType.Decimal)).Value = sDecimoTercerSueldo;
            myCMD.Parameters.Add(new OracleParameter("Pn_DecimoCuartoSueldo", OracleDbType.Decimal)).Value = sDecimoCuartoSueldo;
            myCMD.Parameters.Add(new OracleParameter("Pn_VacacionesNoGozadas", OracleDbType.Decimal)).Value = sVacacionesNoGozadas;
            myCMD.Parameters.Add(new OracleParameter("Pn_OtrosIngresos", OracleDbType.Decimal)).Value = sOtrosIngresos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Descuentos", OracleDbType.Decimal)).Value = sDescuentos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Bonificacion", OracleDbType.Decimal)).Value = sBonificacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorDespidoIntempestivo", OracleDbType.Decimal)).Value = sValorDespidoIntempestivo;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Liquidacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaLiquidacion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoLiquidacionOut = parameterCodigoLiquidacion.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterCodigoLiquidacion.Value.ToString();
            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }

            myTrans1.Rollback();
            cn.Close();
            return r;
        }

        //--10/10/2019
        //--Nomina/CalculoPagoUtilidades.apsx
        public DataSet ResportePagoUtilidades(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_REPORTE_UTILIDADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_REPUTIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***28/10/2019
        //***Nomina/AcreditacionSueldos.aspx
        public Boolean GrabarAcreditacion(string sCodigoEmpresa, string sFechaRol, string sTipoRol, string sCodigoUsuario, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_ACREDITA_ROL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaRol", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRol).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoRol", OracleDbType.Decimal)).Value = sTipoRol;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }

            myTrans1.Rollback();
            cn.Close();
            return r;
        }

        //--01/12/2020
        //--Nomina/mantEmp.apsx
        public DataSet HistorialEntradaSalida(string sCodigoEmpleado, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LST_ENTRADA_SALIDA_EMP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_emplado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_consulta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--11/01/2021
        //--Nomina/mantEmp.apsx
        public DataSet VerificaActivosAsignados(string sCodigoEmpleado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_VERIFICA_ACTIVOS_BIENES_CTRL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //--20/01/2022
        //--Nomina/mantEmp.apsx
        public DataSet HistorialCargos( string sCodigoEmpleado, string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_HIST_MOV_PERSONAL_CARGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_lista_cargos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //--20/01/2022
        //--Nomina/mantEmp.apsx
        public DataSet HistorialEncargos(string sCodigoEmpleado, string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_HIST_MOV_PERSONAL_ENCARGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_lista_Encargos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //--21/01/2022
        //--Nomina/mantEmp.apsx
        public DataSet HistorialClimaLaboral(string sCodigoEmpleado, string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_HIST_CLIMA_LABORAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_lista_clilab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //--21/01/2022
        //--Nomina/mantEmp.apsx
        public DataSet HistorialDesempeno(string sCodigoEmpleado, string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_HIST_DESEMPENO_EMPLEADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_lista_Desempeno", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //--21/01/2022
        //--Nomina/mantEmp.apsx
        public DataSet HistorialVacaciones(string sCodigoEmpleado, string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_EMPLEADOS_VACACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_dias_vacaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_histo_vacaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        //--21/01/2022
        //--Nomina/mantEmp.apsx
        public DataSet HistorialAmonestaciones(string sCodigoEmpleado, string sCodigoEmpresa, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_HIST_AMONESTACIONES_EMPLEADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empleado", OracleDbType.Decimal)).Value = sCodigoEmpleado;

            myCMD.Parameters.Add("c_hist_amonestaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        public DataSet empleadoLider(string sCodigoEmpresa, string sCodigoUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_EMPLEADO_LIDER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_EMPLEADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean grabaHorasExtraOrdinariaSuple(string sNumeroSolicitud, string sCodigoEmpresa, string sCodigoUsuario, string sAccion,string sFecha, DataTable dt,out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_MANT_HORAS_EXTRAOR_SUPLE";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado_Lider", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_EMPLEADO_LIDER"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_EMPLEADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_Horas_Extraordinarias", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_HORAS_EXTRAORDINARIA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_horas_suplementarias", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_HORAS_SUPLEMENTARIAS"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_horas_nocturnas", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_HORAS_NOCTURNAS"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_solicitud_observaciones", OracleDbType.NVarchar2, 1000)).Value = dt.Rows[i]["SOLICITUD_OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sPVError.Length != 0)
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

        //--21/01/2022
        //--Nomina/mantEmp.apsx
        public DataSet listaHorasExtraSuple(string sCodigoEmpresa, string sNumeroSolicitud, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_HORAS_EXTRAOR_SUPLE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;

            myCMD.Parameters.Add("c_horas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        public Boolean guardarAprobacionHorasExtrasSuple(string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_NOMINAS.P_APROBACION_HORAS_EXTRAOR_SUPLE";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dt.Rows[0]["pn_numero_solicitud"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado_Lider", OracleDbType.Decimal)).Value = dt.Rows[0]["pn_codigo_empleado_Lider"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = dt.Rows[0]["pn_codigo_empleado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_Horas_Extraordinarias", OracleDbType.Decimal)).Value = dt.Rows[0]["pn_Horas_Extraordinarias"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_horas_suplementarias", OracleDbType.Decimal)).Value = dt.Rows[0]["pn_horas_suplementarias"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_Aprobacion_observaciones", OracleDbType.NVarchar2, 1000)).Value = dt.Rows[0]["pv_Aprobacion_observaciones"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sPVError.Length != 0)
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

        public DataSet listaHorasExtraSupleAprobacion(string sCodigoEmpresa, string sCodigoEmpleadoLider, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_HORAS_EX_SU_APROBACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_Codigo_empleado_lider", OracleDbType.Decimal)).Value = sCodigoEmpleadoLider;

            myCMD.Parameters.Add("c_horas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            return dt;
        }

        public DataSet listaLideres(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_EMPLEADOS_LIDERES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_LIDERES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet listaMarcacionesRelojBiometrico(string sidentificacion, string sucursal, string fechaInicio, string fechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_OBTENER_MARCACIONES_CREA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_usuario", OracleDbType.NVarchar2)).Value = sidentificacion;
            myCMD.Parameters.Add(new OracleParameter("pv_sucursal", OracleDbType.NVarchar2)).Value = sucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_inicio", OracleDbType.NVarchar2)).Value = fechaInicio;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_final", OracleDbType.NVarchar2)).Value = fechaFinal;

            myCMD.Parameters.Add(new OracleParameter("C_DATOS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;            

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet listadoSucursales(string codigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB2.P_OBTENER_SUCURSALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add(new OracleParameter("C_DATOS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--28/02/2024
        //--Nomina/mantEmp.aspx
        public DataSet listaTipoEstSuperior(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_TIPO_EST_SUP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("C_TIP_EST_SUP", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--29/02/2024
        //--Nomina/mantEmp.aspx
        public DataSet listaCapacitaciones(string codigoEmpleado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_CAPACITACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = codigoEmpleado;

            myCMD.Parameters.Add(new OracleParameter("C_CAPACITACIONES", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet obtenerHorasIngresadasPorLider(string sCodigoEmpresa, string sCodigoEmpleadoLider, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_LISTA_HORAS_INGRESADAS_X_LIDER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Emp_Lider", OracleDbType.Decimal)).Value = sCodigoEmpleadoLider;

            myCMD.Parameters.Add("C_EMPLEADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public bool eliminarHorasExtraordinariasSuplementarias(string numeroSolicitud, string codigoUsuario, string codigoEmpresa, string codigoEmpleadoLider, string codigoEmpleado, out string pv_error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_NOMINAS.P_ELIMINAR_HORAS_INGRESADAS_X_LIDER";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado_lider", OracleDbType.Decimal)).Value = codigoEmpleadoLider;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empleado", OracleDbType.Decimal)).Value = codigoEmpleado;


            OracleParameter parameterPV_Error = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            pv_error = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || pv_error.Length != 0)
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

        public DataSet BusquedaEmpleadosACargo(string sFilttro, string sTipoBusqueda, string codigoJefeInmediato, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_NOMINAS.P_BUSCA_EMPLEADOS_JEFE_INMEDIATO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFilttro;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 10)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_jefe_inmediato", OracleDbType.Decimal)).Value = codigoJefeInmediato;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_busca_emp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
    }
}
