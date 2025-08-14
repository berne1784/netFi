create or replace package PK_PREVENCION_LAVADO is

  -- Author  : PATRICIO VILLALTA
  -- Created : 15/5/2018 11:57:07
  -- Purpose : DIAGRAMACION DE LA MATRIZ DE PREVENCION DE PREVENCION DE LAVADO DE ACTIVOS Y FINANCIAMIENTO DE DELITOS

  -- Public type declarations
  TYPE ref_cursor IS REF CURSOR;

  --=============================================
  --=============================================
  -- MANTENIMIENTOS DEL MODULO
  --=============================================
  --=============================================

  --FACTORES DE RIESGO
  PROCEDURE P_MANT_FACTOR( Pv_Accion       in varchar2,
                           Pn_codigo       in out number,
                           Pv_Nombre       in varchar2,
                           Pn_Porc_Pondera in number,
                           Pv_CodigoError  out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_FACTOR(pv_tipo_consulta in varchar2,
                              pv_filtro        in varchar2,
                              C_CONSULTA       out ref_cursor,
                              PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  --PONDERACION GENERAL DEL NIVEL DE RIESGO
  PROCEDURE P_MANT_NIVEL_RIESGO( Pv_Accion       in varchar2,
                                 Pn_codigo       in out number,
                                 Pv_descripcion  in varchar2,
                                 Pn_NivRiIni     in number,
                                 Pn_NivRiFin     in number,
                                 Pv_CodigoError  out varchar2);
  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_NIVEL_RIESGO(pv_tipo_consulta in varchar2,
                                    pv_filtro        in varchar2,
                                    C_CONSULTA       out ref_cursor,
                                    PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  --CRITERIOS DE ANALISIS POR FACTOR
  PROCEDURE P_MANT_CRITERIOS( Pv_Accion       in varchar2,
                              Pn_codigo       in out number,
                              Pv_Nombre       in varchar2,
                              Pn_Porcentaje   in number,
                              Pv_CodigoError  out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_CRITERIOS(pv_tipo_consulta in varchar2,
                                 pv_filtro        in varchar2,
                                 C_CONSULTA       out ref_cursor,
                                 PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  --FACTOR - CRITERIO
  PROCEDURE P_CURSORES_FACTOR( C_FACTOR   out ref_cursor,
                               C_CRITERIO out ref_cursor);

  --=============================================
  --=============================================
  --FACTOR - CRITERIO
  PROCEDURE P_CURSORES_FACTOR_CRITERIO( Pn_CodigoFactor   in number,
                                        C_FACTOR_CRITERIO out ref_cursor);

  --=============================================
  --=============================================
  PROCEDURE P_MANT_FACTOR_CRITERIO( Pv_Accion         in varchar2,
                                    Pn_codigoFactor   in number,
                                    Pn_codigoCriterio in number,
                                    Pv_CodigoError    out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_FACTOR_CRITERIO(pv_tipo_consulta in varchar2,
                                       pv_filtro        in varchar2,
                                       C_CONSULTA       out ref_cursor,
                                       PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  --CARACTERISTICAS DEL CRITERIO
  PROCEDURE P_CURSOR_CRITERIO( C_CRITERIO out ref_cursor);

  --=============================================
  --=============================================
  --CARACTERISTICAS DEL CRITERIO
  PROCEDURE P_CURSOR_CRITERIO_CARACTER( Pn_CodigoCriterio         in number,
                                        C_CRITERIO_CARACTERISTICA out ref_cursor);

  --=============================================
  --=============================================
  PROCEDURE P_MANT_CRITERIO_CARACTER( Pv_Accion              in varchar2,
                                      Pn_codigoCriterio      in number,
                                      Pv_DescripcionCaracter in varchar2,
                                      Pn_NivelRiesgo         in number,
                                      Pv_CodigoProd_ActEcon  in varchar2,
                                      Pn_RangoIni            in number,
                                      Pn_RangoFin            in number,
                                      Ln_Bandera             in number,
                                      Pv_CodigoError         out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_CRITERIO_CARACTER(pv_tipo_consulta in varchar2,
                                       pv_filtro        in varchar2,
                                       C_CONSULTA       out ref_cursor,
                                       PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS VALOR ACUMULADO
  PROCEDURE P_PROD_CONF_PORC_VALORACUM( Pv_Accion       in varchar2,
                                        Pn_codigo       in out number,
                                        Pv_Descripcion  in varchar2,
                                        Pn_Porcentaje   in number,
                                        Pn_NivelRiesgo  in number,
                                        Pv_CodigoError  out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_PORC_VALORACUM(pv_tipo_consulta in varchar2,
                                       pv_filtro        in varchar2,
                                       C_CONSULTA       out ref_cursor,
                                       PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS NUMERO DE OPERACIONES ACUMULADOS
  PROCEDURE P_PROD_CONF_NUMOPER_ACUM( Pv_Accion       in varchar2,
                                        Pn_codigo       in out number,
                                        Pv_Descripcion  in varchar2,
                                        Pn_Porcentaje   in number,
                                        Pn_NivelRiesgo  in number,
                                        Pv_CodigoError  out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_NUMOPER_ACUM(pv_tipo_consulta in varchar2,
                                     pv_filtro        in varchar2,
                                     C_CONSULTA       out ref_cursor,
                                     PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS OPERACIONES ACTIVAS
  PROCEDURE P_PROD_CONF_OPER_ACTIVAS( Pv_Accion       in varchar2,
                                      Pn_DiaDesde     in number,
                                      Pn_DiaHasta     in number,
                                      Pv_Descripcion  in varchar2,
                                      Pn_NivelRiesgo  in number,
                                      Pn_codigo       in out number,
                                      Pv_CodigoError  out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_CONF_OPER_ACTIVAS(pv_tipo_consulta in varchar2,
                                          pv_filtro        in varchar2,
                                          C_CONSULTA       out ref_cursor,
                                          PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS OPERACIONES PASIVAS
  PROCEDURE P_PROD_CONF_OPER_PASIVAS( Pv_Accion       in varchar2,
                                      Pn_DiaDesde     in number,
                                      Pn_DiaHasta     in number,
                                      Pv_Descripcion  in varchar2,
                                      Pn_NivelRiesgo  in number,
                                      Pn_codigo       in out number,
                                      Pv_CodigoError  out varchar2);
  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_CONF_OPER_PASIVAS(pv_tipo_consulta in varchar2,
                                          pv_filtro        in varchar2,
                                          C_CONSULTA       out ref_cursor,
                                          PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS OPERACIONES PRECANCELADAS
  PROCEDURE P_PROD_CONF_OPER_PRECANCEL( Pv_Accion       in varchar2,
                                        Pn_PorcDesde     in number,
                                        Pn_PorcHasta     in number,
                                        Pv_Descripcion  in varchar2,
                                        Pn_NivelRiesgo  in number,
                                        Pn_codigo       in out number,
                                        Pv_CodigoError  out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_CONF_OPER_PRECANCE(pv_tipo_consulta in varchar2,
                                            pv_filtro        in varchar2,
                                            C_CONSULTA       out ref_cursor,
                                            PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_SOCIOS (Pn_CodigoEmpresa in number,
                             --C_Socios         out ref_cursor,
                             Pv_error         out varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_PRODUCTO (Pn_CodigoEmpresa in number,
                               Pv_fecIni        in date,
                               Pv_fecFin        in date,
                               Pv_error         out varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_SITGEO (Pn_CodigoEmpresa in number,
                             --C_Socios         out ref_cursor,
                             Pv_error         out varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_CANALVINCULA (Pn_CodigoEmpresa in number,
                                   Pd_fecIni        in date,
                                   Pd_fecFin        in date,
                                   Pv_error         out varchar2);
  --=============================================
  --=============================================

  PROCEDURE P_GENERA_MATRIZ_TABLAS ( Pn_CodigoEmpresa in number,
                                     Pv_fecFin        in date,
                                     Pv_error         out varchar2);

  --=============================================
  --=============================================
  --GENERA SOLO EL REPORTE
  PROCEDURE P_GENERA_MATRIZ (Pn_CodigoEmpresa in number,
                             Pv_fecIni        in date,
                             Pv_fecFin        in date,
                             Pv_error         out varchar2);

  --=============================================
  --=============================================
  --GENERA SOLO EL REPORTE
  PROCEDURE P_DATOS_MATRIZ  (C_matriz         out ref_cursor,
                             Pv_error         out varchar2);

  --=============================================
  --=============================================

  PROCEDURE P_DATOS_MATRIZ_COMPARA  (C_matriz         out ref_cursor);

  --=============================================
  --=============================================

  PROCEDURE P_ALERTA_TIPO_PERSONA(C_CONSULTA       out ref_cursor,
                                  Pv_error         out varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_CONSULTA_ALERTA(PN_CODIGO_TIPO_PERSONA   IN NUMBER,
                              C_CONSULTA               out ref_cursor,
                              Pv_error                 out varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_GUARDAR_ALERTAS(pv_accion                   in varchar2,
                              pn_codigo_empresa           in number,
                              pn_codigo_sucursal          in number,
                              pn_codigo_usuario           in number,
                              pn_codigo_tipo_persona      in number,
                              pn_codigo_alerta            in number,
                              pn_codigo_socio             in number,
                              pv_numero_id                in varchar2,
                              pv_nombres                  in varchar2,
                              pv_observaciones            in varchar2,
                              pv_codigo_terminal          in varchar2,
                              pn_numero_alerta            in out number,
                              Pv_error                    out Varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_CONSULTA_REG_ALERTAS(Pd_fecha_inicial        in date,
                                   Pd_fecha_final          in date,
                                   C_CONSULTA              out ref_cursor,
                                   PV_ERROR                OUT varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_GRABA_DILIGENCIA(pn_numero_alerta        in number,
                               pn_codigo_usuario       in number,
                               Pv_observac_diligencia  in varchar2,
                               PV_ERROR                OUT varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_CONSULTA_ALERTAS_DILEG(Pd_fecha_inicial        in date,
                                    Pd_fecha_final          in date,
                                    C_CONSULTA              out ref_cursor,
                                    PV_ERROR                OUT varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_MANTENIMIENTO_ALERTAS(pv_accion                   in varchar2,
                                    pn_codigo_tipo_persona      in number,
                                    pn_codigo_alerta            in number,
                                    pv_descripcion              in varchar2,
                                    Pv_error                    out Varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_DATOS_SOCIO(pn_codigo_persona   in number,
                          C_DATOS             out ref_cursor,
                          pv_error            out varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_GUARDA_SOCIOS_RESTRIC_ACRED(pv_accion                 in varchar2,
                                          pn_codigo_persona         in number,
                                          pv_acta_numero            in varchar2,
                                          pd_fecha_acta             in date,
                                          pv_resolucion             in varchar2,
                                          pn_monto                  in number,
                                          pv_tipo_cupo              in varchar2,
                                          pv_estado                 in varchar2,
                                          pn_codigo_empresa         in number,
                                          pn_codigo_agencia         in number,
                                          pn_codigo_sucursal        in number,
                                          pn_codigo_usuario         in number,
                                          pv_nombre_maquina         in varchar2,
                                          pn_codigo_restric_acred   in out number,
                                          pv_error                  out varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_BUSQUEDA_SOCIOS_RESTRICCIONES(pv_tipo_busqueda    in varchar2,
                                            pv_param_varchar    in varchar2,
                                            pn_param_number     in number,
                                            pd_fecha_inicial    in date,
                                            pd_fecha_final      in date,
                                            C_SOCIOS_RES        out ref_cursor,
                                            pv_error            out varchar2);
                                    
end PK_PREVENCION_LAVADO;
/
create or replace package body PK_PREVENCION_LAVADO is

  -- Author  : PATRICIO VILLALTA
  -- Created : 15/5/2018 11:57:07
  -- Purpose : DIAGRAMACION DE LA MATRIZ DE PREVENCION DE LAVADO DE ACTIVOS Y FINANCIAMIENTO DE DELITOS

  --=============================================
  --=============================================
  -- MANTENIMIENTOS DEL MODULO
  --=============================================
  --=============================================

  --FACTORES DE RIESGO
  PROCEDURE P_MANT_FACTOR( Pv_Accion       in varchar2,
                           Pn_codigo       in out number,
                           Pv_Nombre       in varchar2,
                           Pn_Porc_Pondera in number,
                           Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from Ri_Ponderacion_Factor_Riesgo
            where CODIGO_FACTOR=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update Ri_Ponderacion_Factor_Riesgo
              set nombre_factor=Pv_Nombre,porcentaje_ponderacion=Pn_Porc_Pondera
              where CODIGO_FACTOR=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_FACTOR- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(codigo_factor),0) + 1
              into Ln_codigo
              from Ri_Ponderacion_Factor_Riesgo;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into Ri_Ponderacion_Factor_Riesgo
              values(Ln_codigo,
                     Pv_Nombre,
                     Pn_Porc_Pondera);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM Ri_Ponderacion_Factor_Riesgo
              where CODIGO_FACTOR=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_FACTOR- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_FACTOR- Error general. ' || sqlerrm;
      return;
  END P_MANT_FACTOR;

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_FACTOR(pv_tipo_consulta in varchar2,
                              pv_filtro        in varchar2,
                              C_CONSULTA       out ref_cursor,
                              PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from Ri_Ponderacion_Factor_Riesgo
          where codigo_factor=pv_filtro
          order by codigo_factor;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from Ri_Ponderacion_Factor_Riesgo
          where nombre_factor like ('%'||pv_filtro||'%')
          order by codigo_factor;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from Ri_Ponderacion_Factor_Riesgo
          order by codigo_factor;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONSULTA_FACTOR- Error general: ' || sqlerrm;
        return;
  END P_CONSULTA_FACTOR;

  --=============================================
  --=============================================
  --PONDERACION GENERAL DEL NIVEL DE RIESGO
  PROCEDURE P_MANT_NIVEL_RIESGO( Pv_Accion       in varchar2,
                                 Pn_codigo       in out number,
                                 Pv_descripcion  in varchar2,
                                 Pn_NivRiIni     in number,
                                 Pn_NivRiFin     in number,
                                 Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from Ri_Ponderacion_Nivel_Riesgo
            where CODIGO=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update Ri_Ponderacion_Nivel_Riesgo
              set descripcion=Pv_descripcion,
                  nivel_riesgo_inicial=Pn_NivRiIni,
                  nivel_riesgo_final=Pn_NivRiFin
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_NIVEL_RIESGO- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(codigo),0) + 1
              into Ln_codigo
              from Ri_Ponderacion_Nivel_Riesgo;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into Ri_Ponderacion_Nivel_Riesgo
              values(Pv_descripcion,
                     Pn_NivRiIni,
                     Pn_NivRiFin,
                     Ln_codigo);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM Ri_Ponderacion_Nivel_Riesgo
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_NIVEL_RIESGO- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_NIVEL_RIESGO- Error general. ' || sqlerrm;
      return;
  END P_MANT_NIVEL_RIESGO;

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_NIVEL_RIESGO(pv_tipo_consulta in varchar2,
                                    pv_filtro        in varchar2,
                                    C_CONSULTA       out ref_cursor,
                                    PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from Ri_Ponderacion_Nivel_Riesgo
          where codigo=pv_filtro
          order by codigo;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from Ri_Ponderacion_Nivel_Riesgo
          where descripcion like ('%'||pv_filtro||'%')
          order by codigo;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from Ri_Ponderacion_Nivel_Riesgo
          order by codigo;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONSULTA_NIVEL_RIESGO- Error general: ' || sqlerrm;
        return;
  END P_CONSULTA_NIVEL_RIESGO;

  --=============================================
  --=============================================
  --CRITERIOS DE ANALISIS POR FACTOR
  PROCEDURE P_MANT_CRITERIOS( Pv_Accion       in varchar2,
                              Pn_codigo       in out number,
                              Pv_Nombre       in varchar2,
                              Pn_Porcentaje   in number,
                              Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from Ri_Criterios
            where CODIGO_CRITERIO=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update Ri_Criterios
              set nombre_criterio=Pv_Nombre,porcentaje=Pn_Porcentaje
              where CODIGO_CRITERIO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_CRITERIOS- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(CODIGO_CRITERIO),0) + 1
              into Ln_codigo
              from Ri_Criterios;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into Ri_Criterios
              values(Ln_codigo,
                     Pv_Nombre,
                     Pn_Porcentaje);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM Ri_Criterios
              where CODIGO_CRITERIO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_CRITERIOS- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_CRITERIOS- Error general. ' || sqlerrm;
      return;
  END P_MANT_CRITERIOS;

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_CRITERIOS(pv_tipo_consulta in varchar2,
                                 pv_filtro        in varchar2,
                                 C_CONSULTA       out ref_cursor,
                                 PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from Ri_Criterios
          where CODIGO_CRITERIO=pv_filtro
          order by CODIGO_CRITERIO;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from Ri_Criterios
          where nombre_criterio like ('%'||pv_filtro||'%')
          order by CODIGO_CRITERIO;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from Ri_Criterios
          order by CODIGO_CRITERIO;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONSULTA_CRITERIOS- Error general: ' || sqlerrm;
        return;
  END P_CONSULTA_CRITERIOS;

  --=============================================
  --=============================================
  --FACTOR - CRITERIO
  PROCEDURE P_CURSORES_FACTOR( C_FACTOR   out ref_cursor,
                               C_CRITERIO out ref_cursor)
  IS
  BEGIN

    OPEN C_FACTOR FOR
      select * from Ri_Ponderacion_Factor_Riesgo ORDER BY CODIGO_FACTOR;

    OPEN C_CRITERIO FOR
      SELECT * FROM Ri_Criterios order by codigo_criterio;
  END P_CURSORES_FACTOR;

  --=============================================
  --=============================================
  --FACTOR - CRITERIO
  PROCEDURE P_CURSORES_FACTOR_CRITERIO( Pn_CodigoFactor   in number,
                                        C_FACTOR_CRITERIO out ref_cursor)
  IS
  BEGIN
      OPEN C_FACTOR_CRITERIO FOR
        SELECT codigo_factor, (select nombre_factor from Ri_Ponderacion_Factor_Riesgo where codigo_factor=a.Codigo_Factor) nombre_factor,
               codigo_criterio, (SELECT nombre_criterio FROM Ri_Criterios where codigo_criterio=a.Codigo_Criterio) nombre_criterio
        FROM Ri_Factor_Criterio a
        WHERE CODIGO_FACTOR=Pn_CodigoFactor order by codigo_factor,codigo_criterio;
  END P_CURSORES_FACTOR_CRITERIO;

  --=============================================
  --=============================================
  PROCEDURE P_MANT_FACTOR_CRITERIO( Pv_Accion         in varchar2,
                                    Pn_codigoFactor   in number,
                                    Pn_codigoCriterio in number,
                                    Pv_CodigoError    out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from Ri_Factor_Criterio
            where CODIGO_FACTOR=Pn_codigoFactor
            AND CODIGO_CRITERIO=Pn_codigoCriterio;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update Ri_Factor_Criterio
              set CODIGO_FACTOR=Pn_codigoFactor,CODIGO_CRITERIO=Pn_codigoCriterio
              where CODIGO_FACTOR=Pn_codigoFactor
              AND CODIGO_CRITERIO=Pn_codigoCriterio;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_FACTOR_CRITERIO- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            --nuevo
            begin
              insert into Ri_Factor_Criterio
              values(Pn_codigoFactor,
                     Pn_codigoCriterio);
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM Ri_Factor_Criterio
              where CODIGO_FACTOR=Pn_codigoFactor
              AND CODIGO_CRITERIO=Pn_codigoCriterio;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_FACTOR_CRITERIO- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_FACTOR_CRITERIO- Error general. ' || sqlerrm;
      return;
  END P_MANT_FACTOR_CRITERIO;

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_FACTOR_CRITERIO(pv_tipo_consulta in varchar2,
                                       pv_filtro        in varchar2,
                                       C_CONSULTA       out ref_cursor,
                                       PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          SELECT codigo_factor, (select nombre_factor from Ri_Ponderacion_Factor_Riesgo where codigo_factor=a.Codigo_Factor) nombre_factor,
                 codigo_criterio, (SELECT nombre_criterio FROM Ri_Criterios where codigo_criterio=a.Codigo_Criterio) nombre_criterio
          FROM Ri_Factor_Criterio a
          where CODIGO_FACTOR=pv_filtro
          order by codigo_factor,codigo_criterio;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          SELECT codigo_factor, (select nombre_factor from Ri_Ponderacion_Factor_Riesgo where codigo_factor=a.Codigo_Factor) nombre_factor,
                 codigo_criterio, (SELECT nombre_criterio FROM Ri_Criterios where codigo_criterio=a.Codigo_Criterio) nombre_criterio
          FROM Ri_Factor_Criterio a
          order by codigo_factor,codigo_criterio;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONSULTA_FACTOR_CRITERIO- Error general: ' || sqlerrm;
        return;
  END P_CONSULTA_FACTOR_CRITERIO;

  --=============================================
  --=============================================
  --CARACTERISTICAS DEL CRITERIO
  PROCEDURE P_CURSOR_CRITERIO( C_CRITERIO out ref_cursor)
  IS
  BEGIN
    OPEN C_CRITERIO FOR
      SELECT * FROM Ri_Criterios order by codigo_criterio;
  END P_CURSOR_CRITERIO;

  --=============================================
  --=============================================
  --CARACTERISTICAS DEL CRITERIO
  PROCEDURE P_CURSOR_CRITERIO_CARACTER( Pn_CodigoCriterio         in number,
                                        C_CRITERIO_CARACTERISTICA out ref_cursor)
  IS
  BEGIN
    OPEN C_CRITERIO_CARACTERISTICA FOR
      SELECT * FROM Ri_Criterio_Nivel_Riesgo WHERE CODIGO_CRITERIO=Pn_CodigoCriterio;
  END P_CURSOR_CRITERIO_CARACTER;

  --=============================================
  --=============================================
  PROCEDURE P_MANT_CRITERIO_CARACTER( Pv_Accion              in varchar2,
                                      Pn_codigoCriterio      in number,
                                      Pv_DescripcionCaracter in varchar2,
                                      Pn_NivelRiesgo         in number,
                                      Pv_CodigoProd_ActEcon  in varchar2,
                                      Pn_RangoIni            in number,
                                      Pn_RangoFin            in number,
                                      Ln_Bandera             in number,
                                      Pv_CodigoError         out varchar2)
  IS
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          if ln_Bandera = 1 then
            DELETE FROM Ri_Criterio_Nivel_Riesgo
            where CODIGO_CRITERIO=Pn_codigoCriterio;
          end if;

          begin
            insert into Ri_Criterio_Nivel_Riesgo
            values(Pn_codigoCriterio,
                   Pv_DescripcionCaracter,
                   Pn_NivelRiesgo,
                   Pv_CodigoProd_ActEcon,
                   Pn_RangoIni,
                   Pn_RangoFin);
          exception when others then
            Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
          end;

      ELSE  --ELIMINAR
            begin
              DELETE FROM Ri_Criterio_Nivel_Riesgo
              where CODIGO_CRITERIO=Pn_codigoCriterio;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_CRITERIO_CARACTER- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_MANT_CRITERIO_CARACTER- Error general. ' || sqlerrm;
      return;
  END P_MANT_CRITERIO_CARACTER;

  --=============================================
  --=============================================

  PROCEDURE P_CONSULTA_CRITERIO_CARACTER(pv_tipo_consulta in varchar2,
                                       pv_filtro        in varchar2,
                                       C_CONSULTA       out ref_cursor,
                                       PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from Ri_Criterio_Nivel_Riesgo
          where CODIGO_CRITERIO=pv_filtro
          order by CODIGO_CRITERIO;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from Ri_Criterio_Nivel_Riesgo
          where CODIGO_CRITERIO=pv_filtro
          order by CODIGO_CRITERIO;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from Ri_Criterio_Nivel_Riesgo
          order by CODIGO_CRITERIO;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONSULTA_CRITERIO_CARACTER- Error general: ' || sqlerrm;
        return;
  END P_CONSULTA_CRITERIO_CARACTER;

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS VALOR ACUMULADO
  PROCEDURE P_PROD_CONF_PORC_VALORACUM( Pv_Accion       in varchar2,
                                        Pn_codigo       in out number,
                                        Pv_Descripcion  in varchar2,
                                        Pn_Porcentaje   in number,
                                        Pn_NivelRiesgo  in number,
                                        Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from RI_PROD_CONF_PORC_VALORACUM
            where codigo=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update RI_PROD_CONF_PORC_VALORACUM
              set descripcion=Pv_Descripcion,porcentaje=Pn_Porcentaje,nivel_riesgo=Pn_NivelRiesgo
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_PORC_VALORACUM- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(CODIGO),0) + 1
              into Ln_codigo
              from RI_PROD_CONF_PORC_VALORACUM;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into RI_PROD_CONF_PORC_VALORACUM
              values(Ln_codigo,
                     Pv_Descripcion,
                     Pn_Porcentaje,
                     Pn_NivelRiesgo);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM RI_PROD_CONF_PORC_VALORACUM
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_PORC_VALORACUM- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_PORC_VALORACUM- Error general. ' || sqlerrm;
      return;
  END P_PROD_CONF_PORC_VALORACUM;

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_PORC_VALORACUM(pv_tipo_consulta in varchar2,
                                 pv_filtro        in varchar2,
                                 C_CONSULTA       out ref_cursor,
                                 PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_PORC_VALORACUM
          where CODIGO=pv_filtro
          order by CODIGO;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_PORC_VALORACUM
          where descripcion like ('%'||pv_filtro||'%')
          order by CODIGO;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_PORC_VALORACUM
          order by CODIGO;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONS_PROD_PORC_VALORACUM- Error general: ' || sqlerrm;
        return;
  END P_CONS_PROD_PORC_VALORACUM;

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS NUMERO DE OPERACIONES ACUMULADOS
  PROCEDURE P_PROD_CONF_NUMOPER_ACUM( Pv_Accion       in varchar2,
                                        Pn_codigo       in out number,
                                        Pv_Descripcion  in varchar2,
                                        Pn_Porcentaje   in number,
                                        Pn_NivelRiesgo  in number,
                                        Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from RI_PROD_CONF_PORC_NUMOPER_ACUM
            where codigo=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update RI_PROD_CONF_PORC_NUMOPER_ACUM
              set descripcion=Pv_Descripcion,porcentaje=Pn_Porcentaje,nivel_riesgo=Pn_NivelRiesgo
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_NUMOPER_ACUM- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(CODIGO),0) + 1
              into Ln_codigo
              from RI_PROD_CONF_PORC_NUMOPER_ACUM;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into RI_PROD_CONF_PORC_NUMOPER_ACUM
              values(Ln_codigo,
                     Pv_Descripcion,
                     Pn_Porcentaje,
                     Pn_NivelRiesgo);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM RI_PROD_CONF_PORC_NUMOPER_ACUM
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_NUMOPER_ACUM- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_NUMOPER_ACUM- Error general. ' || sqlerrm;
      return;
  END P_PROD_CONF_NUMOPER_ACUM;

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_NUMOPER_ACUM(pv_tipo_consulta in varchar2,
                                 pv_filtro        in varchar2,
                                 C_CONSULTA       out ref_cursor,
                                 PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_PORC_NUMOPER_ACUM
          where CODIGO=pv_filtro
          order by CODIGO;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_PORC_NUMOPER_ACUM
          where descripcion like ('%'||pv_filtro||'%')
          order by CODIGO;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_PORC_NUMOPER_ACUM
          order by CODIGO;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONS_PROD_PORC_VALORACUM- Error general: ' || sqlerrm;
        return;
  END P_CONS_PROD_NUMOPER_ACUM;

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS OPERACIONES ACTIVAS
  PROCEDURE P_PROD_CONF_OPER_ACTIVAS( Pv_Accion       in varchar2,
                                      Pn_DiaDesde     in number,
                                      Pn_DiaHasta     in number,
                                      Pv_Descripcion  in varchar2,
                                      Pn_NivelRiesgo  in number,
                                      Pn_codigo       in out number,
                                      Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from RI_PROD_CONF_OPER_ACTIVAS
            where codigo=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update RI_PROD_CONF_OPER_ACTIVAS
              set descripcion=Pv_Descripcion,dias_Desde=Pn_DiaDesde,dias_Hasta=Pn_DiaHasta,
                  nivel_riesgo=Pn_NivelRiesgo
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_ACTIVAS- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(CODIGO),0) + 1
              into Ln_codigo
              from RI_PROD_CONF_OPER_ACTIVAS;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into RI_PROD_CONF_OPER_ACTIVAS
              values(Pn_DiaDesde,
                     Pn_DiaHasta,
                     Pv_Descripcion,
                     Pn_NivelRiesgo,
                     Ln_codigo);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM RI_PROD_CONF_OPER_ACTIVAS
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_ACTIVAS- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_ACTIVAS- Error general. ' || sqlerrm;
      return;
  END P_PROD_CONF_OPER_ACTIVAS;

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_CONF_OPER_ACTIVAS(pv_tipo_consulta in varchar2,
                                          pv_filtro        in varchar2,
                                          C_CONSULTA       out ref_cursor,
                                          PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_ACTIVAS
          where CODIGO=pv_filtro
          order by CODIGO;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_ACTIVAS
          where descripcion like ('%'||pv_filtro||'%')
          order by CODIGO;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_ACTIVAS
          order by CODIGO;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONS_PROD_CONF_OPER_ACTIVAS- Error general: ' || sqlerrm;
        return;
  END P_CONS_PROD_CONF_OPER_ACTIVAS;

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS OPERACIONES PASIVAS
  PROCEDURE P_PROD_CONF_OPER_PASIVAS( Pv_Accion       in varchar2,
                                      Pn_DiaDesde     in number,
                                      Pn_DiaHasta     in number,
                                      Pv_Descripcion  in varchar2,
                                      Pn_NivelRiesgo  in number,
                                      Pn_codigo       in out number,
                                      Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from RI_PROD_CONF_OPER_PASIVAS
            where codigo=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update RI_PROD_CONF_OPER_PASIVAS
              set descripcion=Pv_Descripcion,dias_Desde=Pn_DiaDesde,dias_Hasta=Pn_DiaHasta,
                  nivel_riesgo=Pn_NivelRiesgo
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PASIVAS- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(CODIGO),0) + 1
              into Ln_codigo
              from RI_PROD_CONF_OPER_PASIVAS;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into RI_PROD_CONF_OPER_PASIVAS
              values(Pn_DiaDesde,
                     Pn_DiaHasta,
                     Pv_Descripcion,
                     Pn_NivelRiesgo,
                     Ln_codigo);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM RI_PROD_CONF_OPER_PASIVAS
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PASIVAS- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PASIVAS- Error general. ' || sqlerrm;
      return;
  END P_PROD_CONF_OPER_PASIVAS;

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_CONF_OPER_PASIVAS(pv_tipo_consulta in varchar2,
                                          pv_filtro        in varchar2,
                                          C_CONSULTA       out ref_cursor,
                                          PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_PASIVAS
          where CODIGO=pv_filtro
          order by CODIGO;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_PASIVAS
          where descripcion like ('%'||pv_filtro||'%')
          order by CODIGO;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_PASIVAS
          order by CODIGO;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONS_PROD_CONF_OPER_PASIVAS- Error general: ' || sqlerrm;
        return;
  END P_CONS_PROD_CONF_OPER_PASIVAS;

  --=============================================
  --=============================================
  -- CONFIGURACION FACTOR PRODUCTOS OPERACIONES PRECANCELADAS
  PROCEDURE P_PROD_CONF_OPER_PRECANCEL( Pv_Accion       in varchar2,
                                        Pn_PorcDesde     in number,
                                        Pn_PorcHasta     in number,
                                        Pv_Descripcion  in varchar2,
                                        Pn_NivelRiesgo  in number,
                                        Pn_codigo       in out number,
                                        Pv_CodigoError  out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_codigo number:=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN
          begin
            select 'S'
            into Ln_Existe
            from RI_PROD_CONF_OPER_PRECANCELADA
            where codigo=Pn_codigo;
          exception when no_data_found then
            Ln_Existe:='N';
          end;

          if Ln_Existe='S' then
            begin
              --modifica
              update RI_PROD_CONF_OPER_PRECANCELADA
              set descripcion=Pv_Descripcion,porcentaje_Desde=Pn_PorcDesde,porcentaje_Hasta=Pn_PorcHasta,
                  nivel_riesgo=Pn_NivelRiesgo
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PRECANCEL- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            begin--ontenemos la secuencia para el codigo
              select nvl(max(CODIGO),0) + 1
              into Ln_codigo
              from RI_PROD_CONF_OPER_PRECANCELADA;
            exception when others then
              Pv_CodigoError:='Error al tratar de obtener la secuencia. ' || sqlerrm;
            end;

            --nuevo
            begin
              insert into RI_PROD_CONF_OPER_PRECANCELADA
              values(Pn_PorcDesde,
                     Pn_PorcHasta,
                     Pv_Descripcion,
                     Pn_NivelRiesgo,
                     Ln_codigo);

                Pn_codigo := Ln_codigo;
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
          end if;
      ELSE  --ELIMINAR
            begin
              DELETE FROM RI_PROD_CONF_OPER_PRECANCELADA
              where CODIGO=Pn_codigo;
            exception when others then
              Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PRECANCEL- Error al tratar de eliminar. ' || sqlerrm;
              return;
            end;
      END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='-PK_PREVENCION_LAVADO.P_PROD_CONF_OPER_PRECANCEL- Error general. ' || sqlerrm;
      return;
  END P_PROD_CONF_OPER_PRECANCEL;

  --=============================================
  --=============================================

  PROCEDURE P_CONS_PROD_CONF_OPER_PRECANCE(pv_tipo_consulta in varchar2,
                                            pv_filtro        in varchar2,
                                            C_CONSULTA       out ref_cursor,
                                            PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_PRECANCELADA
          where CODIGO=pv_filtro
          order by CODIGO;
    end if;

    if pv_tipo_consulta='D' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_PRECANCELADA
          where descripcion like ('%'||pv_filtro||'%')
          order by CODIGO;
    end if;

    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          select * from RI_PROD_CONF_OPER_PRECANCELADA
          order by CODIGO;
    end if;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONS_PROD_CONF_OPER_PRECANCE- Error general: ' || sqlerrm;
        return;
  END P_CONS_PROD_CONF_OPER_PRECANCE;


  --=============================================
  --=============================================
  -- GENERACION DE INFORMACION FACTOR SOCIOS
  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_SOCIOS (Pn_CodigoEmpresa in number,
                             --C_Socios         out ref_cursor,
                             Pv_error         out varchar2)
  IS
    Ln_personeria_porcentaje number(16,2):=0;
    Ln_personeria_valor number(16,2):=0;
    Ln_pep_porcentaje number(16,2):=0;
    Ln_pep_valor number(16,2):=0;
    Ln_actividad_econ_procentaje number(16,2):=0;
    Ln_actividad_econ_valor number(16,2):=0;
    Ln_patrimonio_porcentaje number(16,2):=0;
    Ln_patrimonio_valor number(16,2):=0;
    Ln_ingreso_anual_porcentaje number(16,2):=0;
    Ln_ingreso_anual_valor number(16,2):=0;
    Ln_Transac_porcentaje number(16,2):=0;
    Ln_Transac_valor number(16,2):=0;
    Ln_Edad_porcentaje number(16,2):=0;
    Ln_Edad_valor number(16,2):=0;
    Ln_EstadoCivil_porcentaje number(16,2):=0;
    Ln_EstadoCivil_valor number(16,2):=0;
    Ln_Genero_porcentaje number(16,2):=0;
    Ln_Genero_valor number(16,2):=0;
    Ln_NivInstruccion_porcentaje number(16,2):=0;
    Ln_NivInstruccion_valor number(16,2):=0;
    Ln_NacSocio_porcentaje number(16,2):=0;
    Ln_NacSocio_valor number(16,2):=0;
    Ln_TipoPerfil_porcentaje number(16,2):=0;
    Ln_TipoPerfil_valor number(16,2):=0;
    --Ln_Residencia_Socio_porcentaje number(16,2):=0;
    --Ln_Residencia_Socio_valor number(16,2):=0;
    Ln_total_porcentaje number(16,2):=0;
    Ln_total_ponderado number(16,2):=0;
    Ln_NumTotalTransaSocio number:=0;
    Ln_NumTransaCuenta number:=0;
  BEGIN
    delete from ri_factor_socios_valores;
    delete from ri_factor_producto_valores;
    delete from ri_factor_sitgeo_valores;
    delete from ri_factor_canaltran_valores;
    delete from RI_MATRIZ_FACTORES;
    commit;

    /*insert into ri_factor_socios_valores
    select codigo_socio, 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 from socios
    where codigo_estado_soli=1;*/
    INSERT INTO ri_factor_socios_valores
    SELECT p.codigo_persona, 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 
    FROM VIMACOOP.pers_personas p 
         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona;
    --and codigo_socio=146;

    /*insert into ri_factor_producto_valores
    select codigo_socio, 0, 0, 0, 0, 0, 0, 0, 0,0,0,0,0,0,0,0,0,0,0 from socios
    where codigo_estado_soli=1;*/
    INSERT INTO ri_factor_producto_valores
    SELECT p.codigo_persona, 0, 0, 0, 0, 0, 0, 0, 0,0,0,0,0,0,0,0,0,0,0 
    FROM VIMACOOP.pers_personas p 
         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona;    
    --and codigo_socio=146;

    /*insert into ri_factor_sitgeo_valores
    select codigo_socio,0,0,0,0,0,0,0,0  from socios
    where codigo_estado_soli=1;*/
    INSERT INTO ri_factor_sitgeo_valores
    SELECT p.codigo_persona, 0,0,0,0,0,0,0,0
    FROM VIMACOOP.pers_personas p 
         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona;     
    --and codigo_socio=146;

    /*insert into ri_factor_canaltran_valores
    select codigo_socio, 0, 0, 0, 0, 0, 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
    from socios
    where codigo_estado_soli=1;*/
    INSERT INTO ri_factor_canaltran_valores
    SELECT p.codigo_persona, 0, 0, 0, 0, 0, 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
    FROM VIMACOOP.pers_personas p 
         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona;     
    --and codigo_socio=146;

    /*insert into RI_MATRIZ_FACTORES
    select codigo_socio, 0,0,0,0,0,0,0,0,0,0,
                         0,0,0,0,0,0,0,0,0,0,
                         0,0,0,0,0,0,0,0,0,0,
                         0,0,0,0,0,0,0,0,0,0,
                         0,0,0,0,0,0,0,0,0,0,
                         0,0,0,0,0,0,0,0,0,0,
                         0,0,0,0,0,0,0,0,0,0,0,
                         0,0,null,0,SYSDATE
    from socios
    where codigo_estado_soli=1;*/
    --and codigo_socio=146;
    INSERT INTO ri_matriz_factores
    SELECT p.codigo_persona, 0,0,0,0,0,0,0,0,0,0,
                             0,0,0,0,0,0,0,0,0,0,
                             0,0,0,0,0,0,0,0,0,0,
                             0,0,0,0,0,0,0,0,0,0,
                             0,0,0,0,0,0,0,0,0,0,
                             0,0,0,0,0,0,0,0,0,0,
                             0,0,0,0,0,0,0,0,0,0,0,
                             0,0,null,0,SYSDATE
    FROM VIMACOOP.pers_personas p 
         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona;
    commit;
    --==========================================================================================
    --==========================================================================================
    /*for soc in (select codigo_socio,sing_tipopersona, CASE WHEN NVL(expo_politica,'N')='N' THEN 1 ELSE 2 END PEP,
                       (select max(substr(codigo_sector,1,3))
                        from Socios_Trabajo_Principal
                        where codigo_socio=s.codigo_socio
                        and fecha_ingreso=(select max(fecha_ingreso)
                                           from Socios_Trabajo_Principal
                                           where codigo_socio=s.codigo_socio)
                                           ) act_econ,
                       nvl(nvl((select SUM(VALOR) from Socios_Activos_Pasivos_Credito
                        where codigo_socio=s.Codigo_Socio AND TIPO='A'
                        and codigo_empresa=s.codigo_empresa),0)-
                       nvl((select SUM(VALOR) from Socios_Activos_Pasivos_Credito
                        where codigo_socio=s.Codigo_Socio AND TIPO='P'
                        and codigo_empresa=s.codigo_empresa),0),0) patrimonio,
                       nvl(round((select sum(valor) from Socios_Ingresos_Egresos_Cred
                              where codigo_socio=s.codigo_socio
                              and tipo='I' and codigo_empresa=s.codigo_empresa)*12,2),0) ingreso_anual,
                      FLOOR(months_between(sysdate,s.Mcli_Fecnaci)/12) edad,
                      s.Codigo_Estado_Civil,DECODE(s.Mcli_Sexo,'M',1,'F',2,0) genero,
                      s.Codigo_Instruccion,
                      to_number(substr(nvl(trim(Mcli_Lugnaci),'01'),1,2)) nacionalidad,
                      1 tipo_perfil
                from socios s
                where codigo_estado_soli=1
                --and s.Codigo_Socio between 7372 and 7372
                and codigo_empresa=Pn_CodigoEmpresa)*/
      for soc in (
                  select  p.codigo_persona      as codigo_socio,
                          p.codigo_tipo_persona as sing_tipopersona, 
                          case when ( select count(*) from VIMACOOP.Pers_Expuestas_Politicamente
                                      where codigo_persona = p.codigo_persona) > 0
                               then 'SI'
                          else 'NO' end pep,
                                      
                        ( select vs.codigo_sector_trab from v_datos_socios vs
                          where vs.codigo_socio = p.codigo_persona 
                        ) as act_econ,

                     nvl( nvl(( select sum(valor)
                                from VIMACOOP.sifv_cuentas_estado_financiero scef
                                     inner join VIMACOOP.pers_personas pp on pp.codigo_persona = p.codigo_persona
                                                and pp.codigo_tipo_persona = scef.codigo_tipo_persona
                                     left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                and pef.codigo_persona = p.codigo_persona
                                where scef.mayor_auxiliar  = 1
                                and scef.estado            = 'A'
                                and scef.tipo_cuenta       = 'A' ),0 )
                          -
                          nvl(( select sum(valor)
                                from VIMACOOP.sifv_cuentas_estado_financiero scef
                                     inner join VIMACOOP.pers_personas pp on pp.codigo_persona = p.codigo_persona
                                                and pp.codigo_tipo_persona = scef.codigo_tipo_persona
                                     left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                and pef.codigo_persona = p.codigo_persona
                                where scef.mayor_auxiliar  = 1
                                and scef.estado            = 'A'
                                and scef.tipo_cuenta       = 'P' ),0),0
                        ) as patrimonio,
                        
                     nvl( round(( select sum(valor)
                                  from VIMACOOP.sifv_cuentas_estado_financiero scef
                                       inner join VIMACOOP.pers_personas pp on pp.codigo_persona = p.codigo_persona
                                                  and pp.codigo_tipo_persona = scef.codigo_tipo_persona
                                       left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                  and pef.codigo_persona = p.codigo_persona
                                  where scef.mayor_auxiliar = 1
                                  and   scef.estado         = 'A'
                                  and   scef.tipo_cuenta    = 'I' ) *12,2 ),0
                        ) as ingreso_anual,
                                
                          floor(months_between(sysdate,pn.fecha_nacimiento)/12) as edad,
                          pn.codigo_estado_civil,
                          pn.codigo_genero            as genero,
                          pn.codigo_nivel_instruccion as codigo_instruccion,

                        ( select vs.nacionalidad_socio from v_datos_socios vs
                          where vs.codigo_socio = p.codigo_persona 
                        ) as nacionalidad,
                          
                          1 as tipo_perfil
                  from VIMACOOP.pers_personas p 
                       left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                       left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                )                
    loop

      Ln_personeria_porcentaje :=0;
      Ln_personeria_valor :=0;
      Ln_pep_porcentaje :=0;
      Ln_pep_valor :=0;
      Ln_actividad_econ_procentaje :=0;
      Ln_actividad_econ_valor :=0;
      Ln_patrimonio_porcentaje :=0;
      Ln_patrimonio_valor :=0;
      Ln_ingreso_anual_porcentaje :=0;
      Ln_ingreso_anual_valor :=0;
      Ln_Transac_porcentaje :=0;
      Ln_Transac_valor :=0;
      Ln_Edad_porcentaje :=0;
      Ln_Edad_valor :=0;
      Ln_EstadoCivil_porcentaje :=0;
      Ln_EstadoCivil_valor :=0;
      Ln_Genero_porcentaje :=0;
      Ln_Genero_valor :=0;
      Ln_NivInstruccion_porcentaje :=0;
      Ln_NivInstruccion_valor :=0;
      Ln_NacSocio_porcentaje :=0;
      Ln_NacSocio_valor :=0;
      Ln_TipoPerfil_porcentaje :=0;
      Ln_TipoPerfil_valor :=0;
      --Ln_Residencia_Socio_porcentaje :=0;
      --Ln_Residencia_Socio_valor :=0;
      Ln_total_porcentaje :=0;
      Ln_total_ponderado :=0;

      --Personeria
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_personeria_porcentaje,Ln_personeria_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=1
        and codigo=soc.Sing_Tipopersona;
      exception
        when no_data_found then
          Ln_personeria_porcentaje:=0;
          Ln_personeria_valor:=0;
        when others then
          Ln_personeria_porcentaje:=0;
          Ln_personeria_valor:=0;
      end;

      --PEP
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)               
        into Ln_pep_porcentaje, Ln_pep_valor FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=2
        and codigo=soc.Pep;
      exception
        when no_data_found then
          Ln_pep_porcentaje:=0;
          Ln_pep_valor:=0;
        when others then
          Ln_pep_porcentaje:=0;
          Ln_pep_valor:=0;
      end;

      --Actividad Economica
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_actividad_econ_procentaje,Ln_actividad_econ_valor FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=3
        and caracteristica=soc.Act_Econ;
      exception
        when no_data_found then
          Ln_actividad_econ_procentaje:=0;
          Ln_actividad_econ_valor:=0;
        when others then
          Ln_actividad_econ_procentaje:=0;
          Ln_actividad_econ_valor:=0;
      end;

      --Patrimonio
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
          into Ln_patrimonio_porcentaje,Ln_patrimonio_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=4
        and codigo=soc.Sing_Tipopersona
        and nvl(soc.Patrimonio,0) between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_patrimonio_porcentaje:=0;
          Ln_patrimonio_valor:=0;
        when others then
          Ln_patrimonio_porcentaje:=0;
          Ln_patrimonio_valor:=0;
      end;

      --Ingresos Anuales
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_ingreso_anual_porcentaje,Ln_ingreso_anual_valor FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=5
        and nvl(soc.Ingreso_Anual,0) between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_ingreso_anual_porcentaje:=0;
          Ln_ingreso_anual_valor:=0;
        when others then
          Ln_ingreso_anual_porcentaje:=0;
          Ln_ingreso_anual_valor:=0;
      end;

      --Transaccionalidad
      begin
        select sum(Efectivo_propio+Transferencias_internas_Propio+Transferencias_Externas_Propio)
        into Ln_NumTotalTransaSocio
        from
          (
          select count(*)Efectivo_propio from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between trunc(sysdate-30) and trunc(sysdate)
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and codigo_socio=soc.codigo_socio
          and codigo_transaccion in (1,2)
          and movi_total_transa >0
          ),
          (
          select count(*)Transferencias_internas_Propio from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between trunc(sysdate-30) and trunc(sysdate)
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and codigo_transaccion=3
          and codigo_concepto=5
          and codigo_socio=soc.codigo_socio
          and movi_total_efec >0
          ),
          (
          select count(*)Transferencias_Externas_Propio from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between trunc(sysdate-30) and trunc(sysdate)
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and codigo_transaccion=3
          and codigo_concepto=27
          and codigo_socio=soc.codigo_socio
          and movi_total_efec >0);
      exception
        when no_data_found then
          Ln_NumTotalTransaSocio:=0;
        when others then
          Ln_NumTotalTransaSocio:=0;
      end;


      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_Transac_porcentaje,Ln_Transac_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=15
        and nvl(Ln_NumTotalTransaSocio,0) between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_ingreso_anual_porcentaje:=0;
          Ln_ingreso_anual_valor:=0;
        when others then
          Ln_ingreso_anual_porcentaje:=0;
          Ln_ingreso_anual_valor:=0;
      end;

      --Edad
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
          into Ln_Edad_porcentaje,Ln_Edad_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=16
        and nvl(soc.Edad,0) between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_Edad_porcentaje:=0;
          Ln_Edad_valor:=0;
        when others then
          Ln_Edad_porcentaje:=0;
          Ln_Edad_valor:=0;
      end;

      --Estado Civil
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_EstadoCivil_porcentaje,Ln_EstadoCivil_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=17
        and codigo=soc.Codigo_Estado_Civil;
      exception
        when no_data_found then
          Ln_EstadoCivil_porcentaje:=0;
          Ln_EstadoCivil_valor:=0;
        when others then
          Ln_EstadoCivil_porcentaje:=0;
          Ln_EstadoCivil_valor:=0;
      end;

      --Genero
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_Genero_porcentaje,Ln_Genero_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=18
        and codigo=soc.Genero;
      exception
        when no_data_found then
          Ln_Genero_porcentaje:=0;
          Ln_Genero_valor:=0;
        when others then
          Ln_Genero_porcentaje:=0;
          Ln_Genero_valor:=0;
      end;

      --Nivel de Instruccion
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_NivInstruccion_porcentaje,Ln_NivInstruccion_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=19
        and codigo=soc.Codigo_Instruccion;
      exception
        when no_data_found then
          Ln_NivInstruccion_porcentaje:=0;
          Ln_NivInstruccion_valor:=0;
        when others then
          Ln_NivInstruccion_porcentaje:=0;
          Ln_NivInstruccion_valor:=0;
      end;

      --nacionalidad cliente
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_NacSocio_porcentaje,Ln_NacSocio_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=20
        and codigo=soc.Nacionalidad;
      exception
        when no_data_found then
          Ln_NacSocio_porcentaje:=0;
          Ln_NacSocio_valor:=0;
        when others then
          Ln_NacSocio_porcentaje:=0;
          Ln_NacSocio_valor:=0;
      end;

      --Tipo de Perfil
      begin
        select nivel_riesgo,
               round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=1)/100),2)
        into Ln_TipoPerfil_porcentaje,Ln_TipoPerfil_valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=21
        and codigo=soc.Tipo_Perfil;
      exception
        when no_data_found then
          Ln_TipoPerfil_porcentaje:=0;
          Ln_TipoPerfil_valor:=0;
        when others then
          Ln_TipoPerfil_porcentaje:=0;
          Ln_TipoPerfil_valor:=0;
      end;

      /*
      --Residencia cliente
      begin
        select nivel_riesgo,
              round(nvl(Ri_Criterio_Nivel_Riesgo.Nivel_Riesgo,0)* (select nvl(porcentaje,0)/100
              FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
        into Ln_Residencia_Socio_porcentaje,Ln_Residencia_Socio_valor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO in (16)
        and codigo in (select to_number(substr(mcli_lugar_dir,2,8)) from Socios_Direcciones where codigo_socio=soc.Codigo_Socio and rownum=1);
      exception
        when no_data_found then
          Ln_NacSocio_porcentaje:=0;
          Ln_NacSocio_valor:=0;
        when others then
          Ln_NacSocio_porcentaje:=0;
          Ln_NacSocio_valor:=0;
      end;
      */

      select Ln_personeria_porcentaje +  Ln_pep_porcentaje +  Ln_actividad_econ_procentaje +
             Ln_patrimonio_porcentaje  +  Ln_ingreso_anual_porcentaje + Ln_Transac_porcentaje +
             Ln_Edad_porcentaje + Ln_EstadoCivil_porcentaje + Ln_Genero_porcentaje +
             Ln_NivInstruccion_porcentaje + Ln_NacSocio_porcentaje + Ln_TipoPerfil_porcentaje
             into Ln_total_porcentaje
      from dual;

      select Ln_personeria_valor +  Ln_pep_valor +  Ln_actividad_econ_valor +
             Ln_patrimonio_valor  +  Ln_ingreso_anual_valor + Ln_Transac_valor +
             Ln_Edad_valor + Ln_EstadoCivil_valor + Ln_Genero_valor +
             Ln_NivInstruccion_valor + Ln_NacSocio_valor + Ln_TipoPerfil_valor
             into Ln_total_ponderado
      from dual;

      --FACTOR CLIENTES
      update ri_factor_socios_valores set codigo_socio=soc.Codigo_Socio,
                                          personeria_porcentaje=Ln_personeria_porcentaje,
                                          personeria_valor=Ln_personeria_valor,
                                          pep_porcentaje=Ln_pep_porcentaje,
                                          pep_valor=Ln_pep_valor,
                                          actividad_econ_procentaje=Ln_actividad_econ_procentaje,
                                          actividad_econ_valor=Ln_actividad_econ_valor,
                                          patrimonio_porcentaje=Ln_patrimonio_porcentaje,
                                          patrimonio_valor=Ln_patrimonio_valor,
                                          ingreso_anual_porcentaje=Ln_ingreso_anual_porcentaje,
                                          ingreso_anual_valor=Ln_ingreso_anual_valor,
                                          TRANSA_PORCENTAJE=Ln_Transac_porcentaje,
                                          TRANSA_VALOR=Ln_Transac_valor,
                                          EDAD_PORCENTAJE=Ln_Edad_porcentaje,
                                          EDAD_VALOR=Ln_Edad_valor,
                                          ESTADOCIVIL_PORCENTAJE=Ln_EstadoCivil_porcentaje,
                                          ESTADOCIVIL_VALOR=Ln_EstadoCivil_valor,
                                          GENERO_PORCENTAJE=Ln_Genero_porcentaje,
                                          GENERO_VALOR=Ln_Genero_valor,
                                          INSTRUCCION_PORCENTAJE=Ln_NivInstruccion_porcentaje,
                                          INSTRUCCION_VALOR=Ln_NivInstruccion_valor,
                                          NACIONALIDAD_PORCENTAJE=Ln_NacSocio_porcentaje,
                                          NACIONALIDAD_VALOR=Ln_NacSocio_valor,
                                          TIPOPERFIL_PORCENTAJE=Ln_TipoPerfil_porcentaje,
                                          TIPOPERFIL_VALOR=Ln_TipoPerfil_valor,
                                          total_porcentaje=Ln_total_porcentaje,
                                          total_ponderado=Ln_total_ponderado
      where codigo_socio=soc.Codigo_Socio;

      update RI_MATRIZ_FACTORES set personeria_porcentaje=Ln_personeria_porcentaje,
                                    personeria_valor=Ln_personeria_valor,
                                    pep_porcentaje=Ln_pep_porcentaje,
                                    pep_valor=Ln_pep_valor,
                                    actividad_econ_procentaje=Ln_actividad_econ_procentaje,
                                    actividad_econ_valor=Ln_actividad_econ_valor,
                                    patrimonio_porcentaje=Ln_patrimonio_porcentaje,
                                    patrimonio_valor=Ln_patrimonio_valor,
                                    ingreso_anual_porcentaje=Ln_ingreso_anual_porcentaje,
                                    ingreso_anual_valor=Ln_ingreso_anual_valor,
                                    TRANSA_PORCENTAJE=Ln_Transac_porcentaje,
                                    TRANSA_VALOR=Ln_Transac_valor,
                                    EDAD_PORCENTAJE=Ln_Edad_porcentaje,
                                    EDAD_VALOR=Ln_Edad_valor,
                                    ESTADOCIVIL_PORCENTAJE=Ln_EstadoCivil_porcentaje,
                                    ESTADOCIVIL_VALOR=Ln_EstadoCivil_valor,
                                    GENERO_PORCENTAJE=Ln_Genero_porcentaje,
                                    GENERO_VALOR=Ln_Genero_valor,
                                    INSTRUCCION_PORCENTAJE=Ln_NivInstruccion_porcentaje,
                                    INSTRUCCION_VALOR=Ln_NivInstruccion_valor,
                                    NACIONALIDAD_PORCENTAJE=Ln_NacSocio_porcentaje,
                                    NACIONALIDAD_VALOR=Ln_NacSocio_valor,
                                    TIPOPERFIL_PORCENTAJE=Ln_TipoPerfil_porcentaje,
                                    TIPOPERFIL_VALOR=Ln_TipoPerfil_valor,
                                    total_porcentaje=Ln_total_porcentaje,
                                    total_ponderado=Ln_total_ponderado
       where codigo_socio=soc.Codigo_Socio;


    end loop;

    --open C_Socios for
    --    select * from ri_factor_socios_valores;


    --==========================================================================================
    --==========================================================================================
    commit;
  END P_FACTOR_SOCIOS;

  --=============================================
  --=============================================
  -- GENERACION DE INFORMACION FACTOR PRODUCTO
  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_PRODUCTO (Pn_CodigoEmpresa in number,
                               Pv_fecIni        in date,
                               Pv_fecFin        in date,
                               Pv_error         out varchar2)
  IS
    Ln_TipoProducto              number:=0;
    Ln_TipoProductoValor         number(16,2):=0;
    Ln_ProductoSocio             number:=0;
    Ln_TotDiasCred               number:=0;
    Ln_NumeroCredito             number:=0;
    Ln_OperActivas               number:=0;
    Ln_OperActivasValor          number:=0;
    Ln_SaldoCuenta               number(16,2):=0;
    Ln_OperPasivas_SinVenc       number:=0;
    Ln_OperPasivas_ConVenc       number:=0;
    Ln_OperPasivas_SinVencValor  number:=0;
    Ln_OperPasivas_ConVencValor  number:=0;
    Ln_DiasPlazoFijo             number:=0;
    Ld_FecIniCred                date:=null;
    Ln_TotaldiasCredito          number:=0;
    Ln_TotalDiasPrecancela       number:=0;
    Ln_PorcActivasPrecancela     number:=0;
    Ln_OperActivasPrecancela     number:=0;
    Ln_PorcPasivasPrecancela     number:=0;
    Ln_OperPasivasPrecancela     number:=0;
    Ln_TotaldiasPF               number:=0;
    Ln_TotalDiasPrecancelaPF     number:=0;
    Ln_SaldoCuentaTotal          number(16,2):=0;
    Ln_NumSocios                 number:=0;
    Ln_MediaValOper              number(16,2):=0;
    Ln_PorcMediaValAcum          number(16,2):=0;
    Ln_MediaNumOper              number(16,2):=0;
    Ln_PorcMediaNumAcum          number(16,2):=0;
    Ln_ValMediaCalculado         number(16,2):=0;
    Ln_NumMediaCalculado         number(16,2):=0;
    Ln_OperActivasPrecancelaVal  number:=0;
    Ln_OperPasivasPrecancelaVal  number:=0;
    Ln_ValOperAcumValor          number:=0;
    Ln_ValOperAcum               number:=0;
    Ln_NumeroTotalTransacciones  number:=0;
    Ln_NumTotalTransaSocio       number:=0;
    Ln_NumTransaCuenta           number:=0;
    Ln_NumOperAcumValor          number(16,2):=0;
    Ln_NumOperAcum               number(16,2):=0;
  BEGIN
    --========================
    --calculo la media del Valor acumulado
    /*select count(codigo_socio) into Ln_NumSocios from socios where codigo_estado_soli=1;*/
    SELECT count(p.codigo_persona) 
    INTO Ln_NumSocios 
    from VIMACOOP.Pers_Personas p 
         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona;

    select sum(saldo_total) into Ln_SaldoCuentaTotal from Capta_Saldos_Diarios_Cuentas
    where fecha=trunc(Pv_fecFin)
    and codigo_producto=1
    and codigo_empresa=Pn_CodigoEmpresa;

    select Ln_SaldoCuentaTotal/Ln_NumSocios into Ln_MediaValOper from dual;

    SELECT porcentaje into Ln_PorcMediaValAcum FROM RI_PROD_CONF_PORC_VALORACUM
    where rownum=1;

    select (Ln_MediaValOper*Ln_PorcMediaValAcum/100) into Ln_ValMediaCalculado from dual;

    --========================
    --numero total de transacciones de depositos
    select count(*) into Ln_NumeroTotalTransacciones
    from Capta_Transacciones_Tn
    where trunc(movi_fecha_transa) between trunc(sysdate-31) and trunc(sysdate)
    and codigo_producto=1
    and codigo_transaccion=1
    and codigo_empresa=Pn_CodigoEmpresa;

    select Ln_NumeroTotalTransacciones/Ln_NumSocios into Ln_MediaNumOper from dual;

    SELECT porcentaje into Ln_PorcMediaNumAcum FROM Ri_Prod_Conf_Porc_Numoper_Acum
    where rownum=1;

    select (Ln_MediaNumOper*Ln_PorcMediaNumAcum/100) into Ln_NumMediaCalculado from dual;


    --========================

    /*for soc in (select codigo_socio from socios s
                where codigo_estado_soli=1
                --and s.Codigo_Socio between 10244 and 10244
                and codigo_empresa=Pn_CodigoEmpresa
                order by codigo_socio)*/
    for soc in ( select p.codigo_persona as codigo_socio 
                 from VIMACOOP.Pers_Personas p 
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                 order by 1
               )                
    loop

      Ln_TipoProducto :=0;
      Ln_TipoProductoValor :=0;
      Ln_ProductoSocio :=0;
      Ln_TotDiasCred :=0;
      Ln_NumeroCredito :=0;
      Ln_OperActivas :=0;
      Ln_OperActivasValor :=0;
      Ln_SaldoCuenta :=0;
      Ln_NumeroTotalTransacciones :=0;
      Ln_OperPasivas_SinVenc :=0;
      Ln_OperPasivas_ConVenc :=0;
      Ln_DiasPlazoFijo :=0;
      Ld_FecIniCred :=null;
      Ln_TotaldiasCredito :=0;
      Ln_TotalDiasPrecancela :=0;
      Ln_PorcActivasPrecancela :=0;
      Ln_OperActivasPrecancela :=0;
      Ln_PorcPasivasPrecancela :=0;
      Ln_OperPasivasPrecancela :=0;
      Ln_TotaldiasPF :=0;
      Ln_TotalDiasPrecancelaPF :=0;
      Ln_ValOperAcum :=0;
      Ln_OperPasivasPrecancelaVal:=0;
      Ln_OperActivasPrecancelaVal:=0;
      Ln_ValOperAcumValor:=0;
      Ln_NumTotalTransaSocio:=0;
      Ln_NumTransaCuenta:=0;

      --tipo Producto
      select max(codigo_producto) into Ln_ProductoSocio from Capta_Cuentas_Socios
      where codigo_socio=soc.Codigo_Socio
      and codigo_producto=1
      and codigo_empresa=Pn_CodigoEmpresa;

      begin
        SELECT nivel_riesgo,
               round(round(nvl(Ln_ProductoSocio,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_TipoProducto,Ln_TipoProductoValor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO=6
        and codigo<>0
        and codigo=Ln_ProductoSocio
        order by codigo;
      exception
        when no_data_found then
          Ln_TipoProducto:=0;
          Ln_TipoProductoValor:=0;
        when others then
          Ln_TipoProducto:=0;
          Ln_TipoProductoValor:=0;
      end;

      --total saldos acumulado se considera solo ahorros a la vista y con el codigo 1
      select nvl(sum(saldo_total),0) into Ln_SaldoCuenta from Capta_Saldos_Diarios_Cuentas
      where fecha=Pv_fecFin
      and codigo_producto=1
      and codigo_socio=soc.Codigo_Socio
      and codigo_empresa=Pn_CodigoEmpresa;

      --total numero transacciones se considera solo ahorros a la vista y con el codigo 1

      for c in (select cuen_numero_cuenta from Capta_Cuentas_Socios
                where codigo_producto=1
                and codigo_socio=soc.Codigo_Socio
                and codigo_empresa=Pn_CodigoEmpresa)
      loop
        Ln_NumTransaCuenta:=0;
        select count(*) into Ln_NumTransaCuenta
        from Capta_Transacciones_Tn
        where trunc(movi_fecha_transa) between trunc(sysdate-31) and trunc(sysdate)
        and cuen_numero_cuenta=c.Cuen_Numero_Cuenta
        and codigo_producto=1
        and codigo_transaccion=1
        and codigo_empresa=Pn_CodigoEmpresa;

        Ln_NumTotalTransaSocio := Ln_NumTotalTransaSocio + Ln_NumTransaCuenta;
      end loop;


      --Operaciones Activas
      begin
        select max(numero_credito) into Ln_NumeroCredito from Cred_Creditos
        where codigo_socio=soc.Codigo_Socio
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when no_data_found then
        Ln_NumeroCredito:=0;
      end ;

      begin
        SELECT max(diasseg) into Ln_TotDiasCred
        FROM  CRED_HISTORIAL_REC_CARTERA
        WHERE TRUNC(FGENERA)=Pv_fecFin
        AND NUMERO_CREDITO=Ln_NumeroCredito;
      exception when no_data_found then
        Ln_TotDiasCred:=0;
      end ;

      begin
        SELECT nivel_riesgo into Ln_OperActivas FROM RI_PROD_CONF_OPER_ACTIVAS
        where Ln_TotDiasCred Between dias_desde and dias_hasta;
      exception when no_data_found then
        Ln_OperActivas:=0;
      end;

      begin
        SELECT round(round(nvl(Ln_OperActivas,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_OperActivasValor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO=7
        and nivel_riesgo=Ln_OperActivas;
      exception
        when no_data_found then
          Ln_OperActivasValor:=0;
        when others then
          Ln_OperActivasValor:=0;
      end;

      --Operaciones Pasivas
      begin
        SELECT nivel_riesgo into Ln_OperPasivas_SinVenc FROM RI_PROD_CONF_OPER_PASIVAS
        where codigo=1;
      exception when no_data_found then
        Ln_OperPasivas_SinVenc:=0;
      end;

      begin
        SELECT round(round(nvl(Ln_OperPasivas_SinVenc,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_OperPasivas_SinVencValor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO=7
        and nivel_riesgo=Ln_OperPasivas_SinVenc;
      exception
        when no_data_found then
          Ln_OperPasivas_SinVencValor:=0;
        when others then
          Ln_OperPasivas_SinVencValor:=0;
      end;


      --Plazo Fijo
      begin
        select max(diasplazo) into Ln_DiasPlazoFijo from capta_certificados_deposito
        where codigo_socio=soc.Codigo_Socio
        and (TRUNC(FECHA_VENCIMIENTO)-Pv_fecFin) >0
        and trunc(fecha_captacion)<=Pv_fecFin
        and estado<>'A'
        and codigo_empresa=1;
      exception
        when no_data_found then
          Ln_DiasPlazoFijo:=0;
        when others then
          Ln_DiasPlazoFijo:=0;
      end;

      begin
        SELECT nivel_riesgo into Ln_OperPasivas_ConVenc FROM RI_PROD_CONF_OPER_PASIVAS
        where Ln_DiasPlazoFijo Between dias_desde and dias_hasta
         and codigo<>1;
      exception when no_data_found then
        Ln_OperPasivas_ConVenc:=0;
      end;

      begin
        SELECT round(round(nvl(Ln_OperPasivas_ConVenc,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_OperPasivas_ConVencValor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO=7
        and nivel_riesgo=Ln_OperPasivas_ConVenc;
      exception
        when no_data_found then
          Ln_OperPasivas_ConVencValor:=0;
        when others then
          Ln_OperPasivas_ConVencValor:=0;
      end;

      --Precancelacion Activa
      begin
        select min(trunc(fecinical)),round(max(trunc(fecfincal))-min(trunc(fecinical)),2)
        into  Ld_FecIniCred,Ln_TotaldiasCredito
        from Cred_Tabla_Amortiza_Variable
        where numero_credito=Ln_NumeroCredito
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when no_data_found then
        Ld_FecIniCred:=null;
        Ln_TotaldiasCredito:=0;
      end;

      begin
        select max(trunc(fecha))-Ld_FecIniCred into Ln_TotalDiasPrecancela
        from Cred_Cabecera_Pagos_Credito
        where cod_concep_precancela >= 1
        and numero_credito=Ln_NumeroCredito
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when no_data_found then
        Ln_TotalDiasPrecancela:=0;
      end;

      IF Ln_TotalDiasPrecancela>0 and Ln_TotaldiasCredito >0 THEN
        select nvl(round((Ln_TotalDiasPrecancela/Ln_TotaldiasCredito)*100,2),0)
        into Ln_PorcActivasPrecancela
        from dual;
      ELSE
        Ln_PorcActivasPrecancela:=0;
      END IF;

      begin
        SELECT nivel_riesgo into Ln_OperActivasPrecancela FROM RI_PROD_CONF_OPER_PRECANCELADA
        where nvl(Ln_PorcActivasPrecancela,0) Between porcentaje_desde and porcentaje_hasta;
      exception when no_data_found then
        Ln_OperActivasPrecancela:=0;
      end;

      begin
        SELECT round(round(nvl(Ln_OperActivasPrecancela,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_OperActivasPrecancelaVal
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO=8
        and nivel_riesgo=Ln_OperActivasPrecancela;
      exception
        when no_data_found then
          Ln_OperActivasPrecancelaVal:=0;
        when others then
          Ln_OperActivasPrecancelaVal:=0;
      end;

      --Precancelacion Pasiva

      begin
        SELECT trunc(a.Fecha_Vencimiento_Ultima)-trunc(b.Fecha_Captacion), b.Diasplazo
        into Ln_TotalDiasPrecancelaPF,Ln_TotaldiasPF
        FROM capta_certdep_precancela a, capta_certificados_deposito b
        where a.codigo_plazo =b.codigo_plazo
        and trunc(fecha_vencimiento_ultima) between Pv_fecIni and Pv_fecFin
        and a.codigo_socio=soc.Codigo_Socio;
      exception
        when no_data_found then
          Ln_TotalDiasPrecancelaPF:=0;
          Ln_TotaldiasPF:=0;
        when others then
          Ln_TotalDiasPrecancelaPF:=0;
          Ln_TotaldiasPF:=0;
      end;

      if Ln_TotalDiasPrecancelaPF>0 then
        select nvl(round((Ln_TotalDiasPrecancelaPF/Ln_TotaldiasPF)*100,2),0)
        into Ln_PorcPasivasPrecancela
        from dual;
      else
        Ln_PorcPasivasPrecancela:=0;
      end if;

      begin
        SELECT nivel_riesgo into Ln_OperPasivasPrecancela FROM RI_PROD_CONF_OPER_PRECANCELADA
        where nvl(Ln_PorcPasivasPrecancela,0) Between porcentaje_desde and porcentaje_hasta;
      exception when no_data_found then
        Ln_PorcPasivasPrecancela:=0;
      end;

      begin
        SELECT round(round(nvl(Ln_OperPasivasPrecancela,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_OperPasivasPrecancelaVal
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO=8
        and nivel_riesgo=Ln_OperPasivasPrecancela;
      exception
        when no_data_found then
          Ln_OperPasivasPrecancelaVal:=0;
        when others then
          Ln_OperPasivasPrecancelaVal:=0;
      end;

      --==================================
      --==================================
      --Valor Acumulado de Operaciones
      if Ln_SaldoCuenta>(Ln_MediaValOper+Ln_ValMediaCalculado) then
        Ln_ValOperAcum:=3;
      end if;
      if Ln_SaldoCuenta<(Ln_MediaValOper-Ln_ValMediaCalculado) then
        Ln_ValOperAcum:=1;
      end if;
      if Ln_SaldoCuenta=Ln_ValMediaCalculado then
        Ln_ValOperAcum:=2;
      end if;

      begin
        SELECT round(round(nvl(Ln_ValOperAcum,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_ValOperAcumValor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE nivel_riesgo=Ln_ValOperAcum
        and CODIGO_CRITERIO=8;
      exception
        when no_data_found then
          Ln_ValOperAcumValor:=0;
        when others then
          Ln_ValOperAcumValor:=0;
      end;

      --====================================
      --numero de operaciones por socio

      if Ln_NumTotalTransaSocio>(Ln_MediaNumOper+Ln_NumMediaCalculado) then
        Ln_NumOperAcum:=3;
      end if;
      if Ln_NumTotalTransaSocio<(Ln_MediaNumOper-Ln_NumMediaCalculado) then
        Ln_NumOperAcum:=1;
      end if;
      if Ln_NumTotalTransaSocio=Ln_NumMediaCalculado then
        Ln_NumOperAcum:=2;
      end if;

      begin
        SELECT round(round(nvl(Ln_NumOperAcum,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=2)/100),2)
        into Ln_NumOperAcumValor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE nivel_riesgo=Ln_NumOperAcum
        and CODIGO_CRITERIO=8;
      exception
        when no_data_found then
          Ln_NumOperAcumValor:=0;
        when others then
          Ln_NumOperAcumValor:=0;
      end;

      --==============================================
      update ri_factor_producto_valores a
      set Tipo_Producto=Ln_TipoProducto,
          TIPO_PRODUCTO_VALOR=Ln_TipoProductoValor,
          PLAZO_ACTIVAS=Ln_OperActivas,
          PLAZO_ACTIVAS_VALOR=Ln_OperActivasValor,
          PLAZO_PASIVAS_SIN_VENCIMIENTO=Ln_OperPasivas_SinVenc,
          PLAZO_PASIVAS_SIN_VENC_VALOR=Ln_OperPasivas_SinVencValor,
          PLAZO_PASIVAS_CON_VENCIMIENTO=Ln_OperPasivas_ConVenc,
          PLAZO_PASIVAS_CON_VENC_VALOR=Ln_OperPasivas_ConVencValor,
          PRECANCELADAS_ACTIVAS=Ln_OperActivasPrecancela,
          PRECANCELADAS_ACTIVAS_VALOR=Ln_OperActivasPrecancelaVal,
          PRECANCELADAS_PASIVAS=Ln_OperPasivasPrecancela,
          PRECANCELADAS_PASIVAS_VALOR=Ln_OperPasivasPrecancelaVal,
          VALOR_OPERACIONES_ACUMULADO=Ln_ValOperAcum,
          VALOR_OPERAC_ACUMULA_VALOR=Ln_ValOperAcumValor,
          NUM_OPERACIONES_ACUMULADO=Ln_NumOperAcum,
          NUM_OPERAC_ACUMULA_VALOR=Ln_NumOperAcumValor,
          TOTAL_PORCENTAJE_FACTPROD=Ln_TipoProducto+Ln_OperActivas+Ln_OperPasivas_SinVenc+Ln_OperPasivas_ConVenc+Ln_OperActivasPrecancela+Ln_OperPasivasPrecancela+Ln_ValOperAcum+Ln_NumOperAcum,
          TOTAL_PONDERADO_FACTPROD=Ln_TipoProductoValor+Ln_OperActivasValor+Ln_OperPasivas_SinVencValor+Ln_OperPasivas_ConVencValor+Ln_OperActivasPrecancelaVal+Ln_OperPasivasPrecancelaVal+Ln_ValOperAcumValor+Ln_NumOperAcumValor
      where codigo_socio=soc.Codigo_Socio;

      update RI_MATRIZ_FACTORES set Tipo_Producto=Ln_TipoProducto,
                                    TIPO_PRODUCTO_VALOR=Ln_TipoProductoValor,
                                    PLAZO_ACTIVAS=Ln_OperActivas,
                                    PLAZO_ACTIVAS_VALOR=Ln_OperActivasValor,
                                    PLAZO_PASIVAS_SIN_VENCIMIENTO=Ln_OperPasivas_SinVenc,
                                    PLAZO_PASIVAS_SIN_VENC_VALOR=Ln_OperPasivas_SinVencValor,
                                    PLAZO_PASIVAS_CON_VENCIMIENTO=Ln_OperPasivas_ConVenc,
                                    PLAZO_PASIVAS_CON_VENC_VALOR=Ln_OperPasivas_ConVencValor,
                                    PRECANCELADAS_ACTIVAS=Ln_OperActivasPrecancela,
                                    PRECANCELADAS_ACTIVAS_VALOR=Ln_OperActivasPrecancelaVal,
                                    PRECANCELADAS_PASIVAS=Ln_OperPasivasPrecancela,
                                    PRECANCELADAS_PASIVAS_VALOR=Ln_OperPasivasPrecancelaVal,
                                    VALOR_OPERACIONES_ACUMULADO=Ln_ValOperAcum,
                                    VALOR_OPERAC_ACUMULA_VALOR=Ln_ValOperAcumValor,
                                    NUM_OPERACIONES_ACUMULADO=Ln_NumOperAcum,
                                    NUM_OPERAC_ACUMULA_VALOR=Ln_NumOperAcumValor,
                                    TOTAL_PORCENTAJE_FACTPROD=Ln_TipoProducto+Ln_OperActivas+Ln_OperPasivas_SinVenc+Ln_OperPasivas_ConVenc+Ln_OperActivasPrecancela+Ln_OperPasivasPrecancela+Ln_ValOperAcum+Ln_NumOperAcum,
                                    TOTAL_PONDERADO_FACTPROD=Ln_TipoProductoValor+Ln_OperActivasValor+Ln_OperPasivas_SinVencValor+Ln_OperPasivas_ConVencValor+Ln_OperActivasPrecancelaVal+Ln_OperPasivasPrecancelaVal+Ln_ValOperAcumValor+Ln_NumOperAcumValor
      where codigo_socio=soc.Codigo_Socio;

    end loop;
    COMMIT;
  exception when others then
    Pv_error:=sqlerrm||Ln_NumeroCredito;
  END P_FACTOR_PRODUCTO;


  --=============================================
  --=============================================
  -- GENERACION DE INFORMACION FACTOR SITUACION GEOGRAFICA
  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_SITGEO (Pn_CodigoEmpresa in number,
                             --C_Socios         out ref_cursor,
                             Pv_error         out varchar2)
  IS
    Ln_NacSocio_porcentaje number(16,2):=0;
    Ln_NacSocio_valor number(16,2):=0;
    Ln_OfiVinc_porcentaje number(16,2):=0;
    Ln_OfiVinc_valor number(16,2):=0;

  BEGIN

    /*FOR soc IN (select codigo_socio,
                      (select codigo_provincia from Sifv_Sucursales where codigo_sucursal=socios.Codigo_Sucursal) codProvincia
                from socios
                where codigo_estado_soli=1
                --and Codigo_Socio between 3539 and 3539
                and codigo_empresa=Pn_CodigoEmpresa
                order by codigo_socio)*/
    FOR soc IN ( select 
                         p.codigo_persona as codigo_socio,
                       ( select ag.codigo_provincia
                         from  VIMACOOP.Sifv_Agencias ag 
                         where ag.codigo_agencia =( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  
                       ) as codProvincia
                 from VIMACOOP.pers_personas p 
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                 order by 1
               )
    LOOP

    Ln_NacSocio_porcentaje :=0;
    Ln_NacSocio_valor :=0;
    Ln_OfiVinc_porcentaje :=0;
    Ln_OfiVinc_valor :=0;
    
    --nacionalidad cliente
      begin
        /*select nivel_riesgo,
              round(round(nvl(Ri_Criterio_Nivel_Riesgo.Nivel_Riesgo,0)* (select nvl(porcentaje,0)/100
              FROM RI_CRITERIOS 
              where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=4)/10),2)
        into Ln_NacSocio_porcentaje, Ln_NacSocio_valor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO in (13)
        and codigo in (select to_number(substr(mcli_lugnaci,1,2)) from socios where codigo_socio=soc.Codigo_Socio);*/
        SELECT  nivel_riesgo,
                round(round(nvl(ri_criterio_nivel_riesgo.nivel_riesgo,0) 
                  * 
                ( select nvl(porcentaje,0)/100
                  from ri_criterios 
                  where codigo_criterio = ri_criterio_nivel_riesgo.codigo_criterio),2)
                  *
               (( select porcentaje_ponderacion 
                  from ri_ponderacion_factor_riesgo 
                  where codigo_factor=4)/10),2 )
        INTO  ln_nacsocio_porcentaje, ln_nacsocio_valor
        FROM  ri_criterio_nivel_riesgo
        WHERE codigo_criterio in (13)
        AND   codigo in  ( select to_number(substr(pn.fecha_nacimiento,1,2)) 
                           from VIMACOOP.pers_personas p
                                left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                           where p.codigo_persona = soc.codigo_socio);        
      exception
        when no_data_found then
          Ln_NacSocio_porcentaje:=0;
          Ln_NacSocio_valor:=0;
        when others then
          Ln_NacSocio_porcentaje:=0;
          Ln_NacSocio_valor:=0;
      end;

      --oficina vinculacion
      begin
        SELECT nivel_riesgo,
              round(round(nvl(Ri_Criterio_Nivel_Riesgo.Nivel_Riesgo,0)* (select nvl(porcentaje,0)/100
              FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=4)/10),2)
        into Ln_OfiVinc_porcentaje, Ln_OfiVinc_valor
        FROM Ri_Criterio_Nivel_Riesgo
        WHERE CODIGO_CRITERIO in (12)
        and codigo = soc.Codprovincia ;
      exception
        when no_data_found then
          Ln_OfiVinc_porcentaje:=0;
          Ln_OfiVinc_valor:=0;
        when others then
          Pv_error:= 'Socio #:'||soc.Codigo_Socio||' codigo_criterio:'||12||' Error:'||Sqlerrm;
          rollback;
          return;
      end;

      update ri_factor_sitgeo_valores a
      set NACIONAL_SOCIO_PORCENTAJE=Ln_NacSocio_porcentaje,
          NACIONAL_SOCIO_VALOR=Ln_NacSocio_valor,
          OFICINA_VINCULACION_PORCENTAJE=Ln_OfiVinc_porcentaje,
          OFICINA_VINCULACION_VALOR=Ln_OfiVinc_valor,
          TOTAL_PORCENTAJE=nvl(Ln_NacSocio_porcentaje,0)+nvl(Ln_OfiVinc_porcentaje,0),
          TOTAL_VALOR=nvl(Ln_NacSocio_valor,0)+nvl(Ln_OfiVinc_valor,0)
      where codigo_socio=soc.Codigo_Socio;

      update RI_MATRIZ_FACTORES
      set NACIONAL_SOCIO_PORCENTAJE=Ln_NacSocio_porcentaje,
          NACIONAL_SOCIO_VALOR=Ln_NacSocio_valor,
          OFICINA_VINCULACION_PORCENTAJE=Ln_OfiVinc_porcentaje,
          OFICINA_VINCULACION_VALOR=Ln_OfiVinc_valor,
          TOTAL_PORCENTAJE_SITGEO=nvl(Ln_NacSocio_porcentaje,0)+nvl(Ln_OfiVinc_porcentaje,0),
          TOTAL_VALOR_SITGEO=nvl(Ln_NacSocio_valor,0)+nvl(Ln_OfiVinc_valor,0)
      where codigo_socio=soc.Codigo_Socio;

    END LOOP;
    --============================================================
    --============================================================
    commit;

  END P_FACTOR_SITGEO;

  --=============================================
  --=============================================
  -- GENERACION DE INFORMACION FACTOR CANAL DE VINCULACION
  --=============================================
  --=============================================
  PROCEDURE P_FACTOR_CANALVINCULA (Pn_CodigoEmpresa in number,
                                   Pd_fecIni        in date,
                                   Pd_fecFin        in date,
                                   Pv_error         out varchar2)
  IS
    Ln_ventanilla_propia number(16,2):=0;
    Ln_ventanilla_terceros number(16,2):=0;
    Ln_ventanilla_propia_Porc number(16,2):=0;
    Ln_ventanilla_propia_Valor number(16,2):=0;
    Ln_ventanilla_terceros_Porc number(16,2):=0;
    Ln_ventanilla_terceros_Valor number(16,2):=0;

    Ln_Efectivo_Propio number(16,2):=0;
    Ln_Cheque_Propio number(16,2):=0;
    Ln_Transf_Propia_Interna number(16,2):=0;
    Ln_Transf_Propia_Externa number(16,2):=0;
    Ln_Efectivo_Propio_Porc number(16,2):=0;
    Ln_Efectivo_Propio_Valor number(16,2):=0;
    Ln_Cheque_Propio_Porc number(16,2):=0;
    Ln_Cheque_Propio_Valor number(16,2):=0;
    Ln_Transf_Propia_Interna_Porc number(16,2):=0;
    Ln_Transf_Propia_Interna_Valor number(16,2):=0;
    Ln_Transf_Propia_Externa_Porc number(16,2):=0;
    Ln_Transf_Propia_Externa_Valor number(16,2):=0;


    Ln_total_Valor number(16,2):=0;
    ln_total_porc_canal number(16,2):=0;
    Ln_PonderacionTotalSocio number(16,2):=0;
    Lv_DescPondTotalSocio    varchar2(30):=null;
    Ln_CodigoPondTotalSocio    number:=0;
  BEGIN

    /*FOR soc IN (select codigo_socio
                from socios
                where codigo_estado_soli=1
                --and Codigo_Socio between 2901 and 2901
                and codigo_empresa=Pn_CodigoEmpresa
                order by codigo_socio)*/
    FOR soc IN ( select p.codigo_persona as codigo_socio
                 from VIMACOOP.pers_personas p 
                      left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                      left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                  order by 1
               )               
                
    LOOP
      ln_total_porc_canal:=0;
      --Lugar en donde transaccionan
      begin
        select ventanilla_propia,ventanilla_terceros,Efectivo_propio,Cheque_propio,
               Transf_internas_PropioCre+Transf_internas_PropioDeb,
               Transf_Externas_PropioCre+Transf_Externas_PropioDeb
        into Ln_ventanilla_propia,Ln_ventanilla_terceros,Ln_Efectivo_Propio,Ln_Cheque_Propio, 
             Ln_Transf_Propia_Interna,Ln_Transf_Propia_Externa
        from
          (
          select count(*)ventanilla_propia from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and codigo_socio=soc.codigo_socio
          and a.codigo_empresa=1
          and codigo_transaccion in (1,2)
          ),
          (select count(*)ventanilla_terceros from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and a.codigo_empresa=1
          and codigo_socio=soc.codigo_socio
          and codigo_transaccion in (3,4)
          ),
          (
          select count(*)Efectivo_propio from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and a.codigo_empresa=1
          and codigo_socio=soc.codigo_socio
          and codigo_transaccion in (1)
          and movi_total_efec >0
          ),
          (
          select count(*) Cheque_propio from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and a.codigo_empresa=1
          and codigo_transaccion in (1)
          and codigo_socio=soc.codigo_socio
          and (movi_total_cheq>0)
          ),
          (
          select count(*)Transf_internas_PropioCre from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and a.codigo_empresa=1
          and codigo_transaccion=3
          and codigo_concepto=5
          and codigo_socio=soc.codigo_socio
          and movi_total_efec >0
          ),
          (
          select count(*)Transf_internas_PropioDeb from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and a.codigo_empresa=1
          and codigo_transaccion=4
          and codigo_concepto=2
          and codigo_socio=soc.codigo_socio
          and movi_total_efec >0
          ),
          (
          select count(*)Transf_Externas_PropioCre from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and a.codigo_empresa=1
          and codigo_transaccion=3
          and codigo_concepto=27
          and codigo_socio=soc.codigo_socio
          and movi_total_efec >0),
          (
          select count(*)Transf_Externas_PropioDeb from Capta_Transacciones_Tn a,Capta_Cuentas_Socios b
          where trunc(a.movi_fecha_transa) between Pd_fecini and Pd_fecfin
          and a.Cuen_Numero_Cuenta=b.Cuen_Numero_Cuenta
          and a.Codigo_Producto=b.Codigo_Producto
          and a.codigo_producto=1
          and a.codigo_empresa=1
          and codigo_transaccion=4
          and codigo_concepto=4
          and codigo_socio=soc.codigo_socio
          and movi_total_efec >0);
      exception
        when no_data_found then
          Ln_ventanilla_propia:=0;
          Ln_ventanilla_terceros:=0;
        when others then
          Ln_ventanilla_propia:=0;
          Ln_ventanilla_terceros:=0;
      end;

      --===============================
      begin
        select nivel_riesgo,
               round((round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=3)/10),2))/2)
        into Ln_ventanilla_propia_Porc, Ln_ventanilla_propia_Valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=9
        and codigo=1
        and Ln_ventanilla_propia between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_ventanilla_propia_Porc:=0;
          Ln_ventanilla_propia_Valor:=0;
        when others then
          Ln_ventanilla_propia_Porc:=0;
          Ln_ventanilla_propia_Valor:=0;
      end;

      begin
        select nivel_riesgo,
               round((round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=RI_CRITERIO_NIVEL_RIESGO.Codigo_Criterio),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=3)/10),2))/2)
        into Ln_ventanilla_terceros_Porc, Ln_ventanilla_terceros_Valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=9
        and codigo=2
        and Ln_ventanilla_terceros between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_ventanilla_terceros_Porc:=0;
          Ln_ventanilla_terceros_Valor:=0;
        when others then
          Ln_ventanilla_terceros_Porc:=0;
          Ln_ventanilla_terceros_Valor:=0;
      end;

      --===============================
      --===============================
      begin
        select nivel_riesgo,
               round((round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=9),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=3)/10),2))/4)
        into Ln_Efectivo_Propio_Porc, Ln_Efectivo_Propio_Valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=10
        and codigo=1
        and Ln_ventanilla_propia between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_ventanilla_propia_Porc:=0;
          Ln_ventanilla_propia_Valor:=0;
        when others then
          Ln_ventanilla_propia_Porc:=0;
          Ln_ventanilla_propia_Valor:=0;
      end;

      begin
        select nivel_riesgo,
               round((round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=9),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=3)/10),2))/4)
        into Ln_Cheque_Propio_Porc, Ln_Cheque_Propio_Valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=10
        and codigo=3
        and Ln_Cheque_Propio between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_Cheque_Propio_Porc:=0;
          Ln_Cheque_Propio_Valor:=0;
        when others then
          Ln_Cheque_Propio_Porc:=0;
          Ln_Cheque_Propio_Valor:=0;
      end;

      begin
        select nivel_riesgo,
               round((round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=9),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=3)/10),2))/4)
        into Ln_Transf_Propia_Externa_Porc, Ln_Transf_Propia_Externa_Valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=10
        and codigo=8
        and Ln_Transf_Propia_Externa between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_Transf_Propia_Externa_Porc:=0;
          Ln_Transf_Propia_Externa_Valor:=0;
        when others then
          Ln_Transf_Propia_Externa_Porc:=0;
          Ln_Transf_Propia_Externa_Valor:=0;
      end;

      begin
        select nivel_riesgo,
              round((round(round(nvl(nivel_riesgo,0)* (select nvl(porcentaje,0)/100 FROM RI_CRITERIOS where codigo_criterio=9),2)
               *((select porcentaje_ponderacion from Ri_Ponderacion_Factor_Riesgo where codigo_factor=3)/10),2))/4)
        into Ln_Transf_Propia_Interna_Porc, Ln_Transf_Propia_Interna_Valor
        FROM RI_CRITERIO_NIVEL_RIESGO
        where codigo_criterio=10
        and codigo=6
        and Ln_Transf_Propia_Interna between rango_ini and rango_fin;
      exception
        when no_data_found then
          Ln_Transf_Propia_Interna_Porc:=0;
          Ln_Transf_Propia_Interna_Valor:=0;
        when others then
          Ln_Transf_Propia_Interna_Porc:=0;
          Ln_Transf_Propia_Interna_Valor:=0;
      end;


      ln_total_porc_canal:=Ln_ventanilla_propia_Porc+Ln_ventanilla_terceros_Porc+Ln_Efectivo_Propio_Porc+
                                      Ln_Cheque_Propio_Porc+Ln_Transf_Propia_Interna_Porc+Ln_Transf_Propia_Externa_Porc;

      Ln_total_Valor:=Ln_ventanilla_propia_Valor+Ln_ventanilla_terceros_Valor+Ln_Efectivo_Propio_Valor+
                                 Ln_Cheque_Propio_valor+Ln_Transf_Propia_Interna_Valor+Ln_Transf_Propia_Externa_Valor;

      update ri_factor_canaltran_valores
         set ventanilla_propia_porcentaje = Ln_ventanilla_propia_Porc,
             ventanilla_propia_valor = Ln_ventanilla_propia_Valor,
             ventanilla_terceros_porcentaje = Ln_ventanilla_terceros_Porc,
             ventanilla_terceros_valor = Ln_ventanilla_terceros_Valor,
             efectivo_propio_porcentaje = Ln_Efectivo_Propio_Porc,
             efectivo_propio_valor = Ln_Efectivo_Propio_Valor,
             cheque_propio_porcentaje = Ln_Cheque_Propio_Porc,
             cheque_propio_valor = Ln_Cheque_Propio_Valor,
             transf_interna_propio_porc = Ln_Transf_Propia_Interna_Porc,
             transf_interna_propio_valor = Ln_Transf_Propia_Interna_Valor,
             transf_externa_propio_porc = Ln_Transf_Propia_Externa_Porc,
             transf_externa_propio_valor = Ln_Transf_Propia_Externa_Valor,
             total_porcentaje = ln_total_porc_canal,
             total_valor = Ln_total_valor
      where codigo_socio=soc.Codigo_Socio;

      begin
        select nvl(Total_Ponderado,0)+nvl(Total_Ponderado_Factprod,0)+nvl(Total_Valor_Sitgeo,0)+nvl(Ln_total_Valor,0)
        into Ln_PonderacionTotalSocio
        from RI_MATRIZ_FACTORES
        where codigo_socio=soc.Codigo_Socio;
      exception when no_data_found then
        Ln_PonderacionTotalSocio:=0;
      end;
      begin
        SELECT CODIGO,DESCRIPCION into Ln_CodigoPondTotalSocio,Lv_DescPondTotalSocio FROM Ri_Ponderacion_Nivel_Riesgo
        WHERE Ln_PonderacionTotalSocio Between NIVEL_RIESGO_INICIAL AND NIVEL_RIESGO_FINAL;
      exception when no_data_found then
        pv_error:=soc.Codigo_Socio;
      end;
      update RI_MATRIZ_FACTORES MF
         set ventanilla_propia_porcentaje = Ln_ventanilla_propia_Porc,
             ventanilla_propia_valor = Ln_ventanilla_propia_Valor,
             ventanilla_terceros_porcentaje = Ln_ventanilla_terceros_Porc,
             ventanilla_terceros_valor = Ln_ventanilla_terceros_Valor,
             efectivo_propio_porcentaje = Ln_Efectivo_Propio_Porc,
             efectivo_propio_valor = Ln_Efectivo_Propio_Valor,
             cheque_propio_porcentaje = Ln_Cheque_Propio_Porc,
             cheque_propio_valor = Ln_Cheque_Propio_Valor,
             transf_interna_propio_porc = Ln_Transf_Propia_Interna_Porc,
             transf_interna_propio_valor = Ln_Transf_Propia_Interna_Valor,
             transf_externa_propio_porc = Ln_Transf_Propia_Externa_Porc,
             transf_externa_propio_valor = Ln_Transf_Propia_Externa_Valor,
             TOTAL_PORCENTAJE_CANAL=Ln_ventanilla_propia_Porc+Ln_ventanilla_terceros_Porc+Ln_Efectivo_Propio_Porc+
                                      Ln_Cheque_Propio_Porc+Ln_Transf_Propia_Interna_Porc+Ln_Transf_Propia_Externa_Porc,
             TOTAL_VALOR_CANAL=Ln_ventanilla_propia_Valor+Ln_ventanilla_terceros_Valor+Ln_Efectivo_Propio_Valor+
                                 Ln_Cheque_Propio_valor+Ln_Transf_Propia_Interna_Valor+Ln_Transf_Propia_Externa_Valor,
             Total_Ponderacion_Socio=mf.Total_Ponderado+mf.Total_Ponderado_Factprod+mf.Total_Valor_Sitgeo+Ln_total_Valor,
             Nivel_Riesgo_Socio=Lv_DescPondTotalSocio,
             codigo_riesgo=Ln_CodigoPondTotalSocio
      where codigo_socio=soc.Codigo_Socio;

    END LOOP;
    --============================================================
    --============================================================
    commit;

  END P_FACTOR_CANALVINCULA;


  --=============================================
  --=============================================
  -- GENERACION DE MATRIZ
  --=============================================
  --=============================================

  PROCEDURE P_GENERA_MATRIZ_TABLAS ( Pn_CodigoEmpresa in number,
                                     Pv_fecFin        in date,
                                     Pv_error         out varchar2)
  IS
    ld_fechaIni date:=null;
    ld_fechaFin date:=trunc(sysdate-4);
  BEGIN
    ld_fechaIni:=to_date('01/'||to_char(ld_fechaFin,'mm/yyyy'),'dd/mm/yyyy');

    P_FACTOR_SOCIOS (Pn_CodigoEmpresa,
                     Pv_error);

    P_FACTOR_PRODUCTO (Pn_CodigoEmpresa,
                       ld_fechaIni,
                       ld_fechaFin,
                       Pv_error);

    P_FACTOR_SITGEO (Pn_CodigoEmpresa,
                     Pv_error);

    P_FACTOR_CANALVINCULA(Pn_CodigoEmpresa,
                          ld_fechaIni,
                          ld_fechaFin,
                          Pv_error);
    COMMIT;

    if trunc(Pv_fecFin) = last_day(trunc(sysdate)) then
      insert into RI_MATRIZ_FACTORES_historial
      SELECT * FROM RI_MATRIZ_FACTORES  order by codigo_socio;
    end if;
    COMMIT;

  END P_GENERA_MATRIZ_TABLAS;

  --=============================================
  --=============================================
  --GENERA SOLO EL REPORTE
  PROCEDURE P_GENERA_MATRIZ (Pn_CodigoEmpresa in number,
                             Pv_fecIni        in date,
                             Pv_fecFin        in date,
                             Pv_error         out varchar2)
  IS
  BEGIN

    P_FACTOR_SOCIOS (Pn_CodigoEmpresa,
                     Pv_error);

    P_FACTOR_PRODUCTO (Pn_CodigoEmpresa,
                       Pv_fecIni,
                       Pv_fecFin,
                       Pv_error);

    P_FACTOR_SITGEO (Pn_CodigoEmpresa,
                     Pv_error);

    P_FACTOR_CANALVINCULA(Pn_CodigoEmpresa,
                          Pv_fecIni,
                          Pv_fecFin,
                          Pv_error);


  END P_GENERA_MATRIZ;

  --=============================================
  --=============================================
  --GENERA SOLO EL REPORTE
  PROCEDURE P_DATOS_MATRIZ  (C_matriz         out ref_cursor,
                             Pv_error         out varchar2)
  IS
  BEGIN

    open c_matriz for
      SELECT codigo_socio, personeria_porcentaje, personeria_valor, pep_porcentaje, pep_valor, actividad_econ_procentaje, actividad_econ_valor, patrimonio_porcentaje, patrimonio_valor, ingreso_anual_porcentaje, ingreso_anual_valor, transa_porcentaje, transa_valor, edad_porcentaje, edad_valor, estadocivil_porcentaje, estadocivil_valor, genero_porcentaje, genero_valor, instruccion_porcentaje, instruccion_valor, nacionalidad_porcentaje, nacionalidad_valor, tipoperfil_porcentaje, tipoperfil_valor, total_porcentaje, total_ponderado, 
             tipo_producto, tipo_producto_valor, plazo_activas, plazo_activas_valor, plazo_pasivas_sin_vencimiento, plazo_pasivas_sin_venc_valor, plazo_pasivas_con_vencimiento, plazo_pasivas_con_venc_valor, precanceladas_activas, precanceladas_activas_valor, precanceladas_pasivas, precanceladas_pasivas_valor, valor_operaciones_acumulado, valor_operac_acumula_valor, num_operaciones_acumulado, num_operac_acumula_valor, total_porcentaje_factprod, total_ponderado_factprod, 
             oficina_vinculacion_porcentaje, oficina_vinculacion_valor total_porcentaje_sitgeo, total_valor_sitgeo, 
             ventanilla_propia_porcentaje, ventanilla_propia_valor, ventanilla_terceros_porcentaje, ventanilla_terceros_valor, efectivo_propio_porcentaje, efectivo_propio_valor, cheque_propio_porcentaje, cheque_propio_valor, transf_interna_propio_porc, transf_interna_propio_valor, transf_externa_propio_porc, transf_externa_propio_valor, efectivo_propio_atm_porcentaje, efectivo_propio_atm_valor, transf_interna_propio_canelect_porc, transf_interna_propio_canelect_valor, transf_externa_propio_canelect_porc, transf_externa_propio_canelect_valor, total_porcentaje_canal, total_valor_canal, total_ponderacion_socio, 
             nivel_riesgo_socio, codigo_riesgo, fecha_genera
      FROM RI_MATRIZ_FACTORES order by codigo_socio;
    Pv_error:=null;

  END P_DATOS_MATRIZ ;
  --=============================================
  --=============================================
  --GENERA EL REPORTE DE COMPARACION DE LOS SOCIOS Q SUBIERON DE NIVEL DE RIESGO
  PROCEDURE P_DATOS_MATRIZ_COMPARA  (C_matriz         out ref_cursor)
  IS
    Ld_FecAnterior date:=ADD_MONTHS(LAST_DAY(TO_char(sysdate,'DD/MM/YYYY')),-1);
  BEGIN
    delete from Ri_Matriz_Factores_compara;
    INSERT INTO Ri_Matriz_Factores_compara
      /*select a.Codigo_Socio,(select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres from socios where codigo_socio=a.Codigo_Socio and codigo_empresa=1) nombres,
             a.Total_Ponderado factsoc_ant,b.Total_Ponderado factsoc_nue,a.Total_Ponderado_Factprod factprod_ant,b.Total_Ponderado_Factprod factprod_nue,
             a.Total_Valor_Sitgeo factsitgeo_ant,b.Total_Valor_Sitgeo factsitgeo_nue, a.Total_Valor_Canal factcanal_ant,b.Total_Valor_Canal factcanal_nue,
             a.Total_Ponderacion_Socio total_ant, b.Total_Ponderacion_Socio total_nue, a.Nivel_Riesgo_Socio nivrie_ant, b.Nivel_Riesgo_Socio nivrie_nue,
             sysdate
      from Ri_Matriz_Factores_Historial a, Ri_Matriz_Factores b
      where a.codigo_socio=b.Codigo_Socio
      and trunc(a.Fecha_Genera)=Ld_FecAnterior
      and a.Codigo_Riesgo<b.Codigo_Riesgo
      order by a.codigo_socio;*/
      SELECT   a.codigo_socio,
             ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                      else pnn.razon_social end 
               from VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.Pers_Personas_no_Naturales pnn on pnn.codigo_persona = p.codigo_persona
               where p.codigo_persona = a.codigo_socio
             ) as nombres,       
               a.total_ponderado          as factsoc_ant,
               b.total_ponderado          as factsoc_nue,
               a.total_ponderado_factprod as factprod_ant,
               b.total_ponderado_factprod as factprod_nue,
               a.total_valor_sitgeo       as factsitgeo_ant,
               b.total_valor_sitgeo       as factsitgeo_nue, 
               a.total_valor_canal        as factcanal_ant,
               b.total_valor_canal        as factcanal_nue,
               a.total_ponderacion_socio  as total_ant, 
               b.total_ponderacion_socio  as total_nue, 
               a.nivel_riesgo_socio       as nivrie_ant, 
               b.nivel_riesgo_socio       as nivrie_nue,
               sysdate
      FROM ri_matriz_factores_historial a, ri_matriz_factores b
      WHERE a.codigo_socio      = b.codigo_socio
      AND trunc(a.fecha_genera) = ld_fecanterior
      AND a.codigo_riesgo       < b.codigo_riesgo
      ORDER BY a.codigo_socio;      
      commit;
      
    open c_matriz for
      SELECT * FROM Ri_Matriz_Factores_compara order by codigo_socio;

  END P_DATOS_MATRIZ_COMPARA ;

  --=============================================
  --=============================================
  PROCEDURE P_ALERTA_TIPO_PERSONA(C_CONSULTA       out ref_cursor,
                                  Pv_error         out varchar2)
  IS
  BEGIN
    OPEN C_CONSULTA FOR
    SELECT *
    FROM RI_ALERTA_TIPO_PERSONA
    ORDER BY CODIGO_TIPO_PERSONA;
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='-PK_PREVENCION_LAVADO.P_ALERTA_TIPO_PERSONA- Error general.. ' || sqlerrm;
  END P_ALERTA_TIPO_PERSONA;

  --=============================================
  --=============================================
  PROCEDURE P_CONSULTA_ALERTA(PN_CODIGO_TIPO_PERSONA   IN NUMBER,
                              C_CONSULTA               out ref_cursor,
                              Pv_error                 out varchar2)
  IS
  BEGIN
    OPEN C_CONSULTA FOR
    SELECT *
    FROM  RI_ALERTAS
    WHERE CODIGO_TIPO_PERSONA=PN_CODIGO_TIPO_PERSONA
    ORDER BY CODIGO_TIPO_PERSONA, CODIGO_ALERTA;
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='-PK_PREVENCION_LAVADO.P_CONSULTA_ALERTA- Error general.. ' || sqlerrm;
  END P_CONSULTA_ALERTA;

  --=============================================
  --=============================================
  PROCEDURE P_GUARDAR_ALERTAS(pv_accion                   in varchar2,
                              pn_codigo_empresa           in number,
                              pn_codigo_sucursal          in number,
                              pn_codigo_usuario           in number,
                              pn_codigo_tipo_persona      in number,
                              pn_codigo_alerta            in number,
                              pn_codigo_socio             in number,
                              pv_numero_id                in varchar2,
                              pv_nombres                  in varchar2,
                              pv_observaciones            in varchar2,
                              pv_codigo_terminal          in varchar2,
                              pn_numero_alerta            in out number,
                              Pv_error                    out Varchar2)

  IS
      ln_secuencia                number := 0;
      ln_existe                   number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then

       begin
          select count(*)
          into ln_existe
          from RI_REGISTRO_ALERTAS
          where numero_alerta=pn_numero_alerta
          and estado='N';
        exception when others then
          Pv_error:= 'PK_PREVENCION_LAVADO.P_GUARDAR_ALERTAS <br> Error al momento de Buscar la alerta. ' || sqlerrm;
          return;
        end;

        if ln_existe=0 then --ingresamos la informacion de Riesgos
            begin
              select SEC_ALERTAS.Nextval secuencia
              into ln_secuencia
              from dual;
            exception when others then
              Pv_error:= 'PK_PREVENCION_LAVADO.P_GUARDAR_ALERTAS <br> Error al momento de Obtener la secuencia del Riesgo. ' || sqlerrm;
              return;
            end;

            begin
              insert into RI_REGISTRO_ALERTAS
              values(pn_codigo_empresa,
                     pn_codigo_usuario,--   NUMBER(5),
                     pn_codigo_sucursal,-- NUMBER(5),
                     sysdate,
                     ln_secuencia, -- numero de alerta
                     pn_codigo_tipo_persona, --
                     pn_codigo_alerta,
                     pn_codigo_socio,
                     pv_numero_id,
                     pv_nombres,
                     pv_observaciones,
                     'N', --ESTADO
                     pv_codigo_terminal,-- VARCHAR2(100),
                     null,
                     null,
                     null
                     );

                     pn_numero_alerta := ln_secuencia;

            exception when others then
              Pv_error:='PK_PREVENCION_LAVADO.P_GUARDAR_ALERTAS <br> Error al momento de guardar el riesgo. ' || sqlerrm;
              return;
            end;
        else
          begin
            update RI_REGISTRO_ALERTAS
            set
                codigo_usuario  = pn_codigo_usuario,
                codigo_empresa  = pn_codigo_empresa,
                codigo_sucursal = pn_codigo_sucursal,
                codigo_terminal = pv_codigo_terminal,
                fecha_sistema   = sysdate,
                codigo_tipo_persona=pn_codigo_tipo_persona, --
                codigo_alerta=pn_codigo_alerta,
                codigo_socio=pn_codigo_socio,
                numero_id=pv_numero_id,
                nombres=pv_nombres,
                observaciones=pv_observaciones
            where numero_alerta=pn_numero_alerta;
          exception when others then
              Pv_error:='PK_PREVENCION_LAVADO.P_GUARDAR_ALERTAS <br> Error al momento de actualizar la alerta. ' || sqlerrm;
              return;
          end;
        end if;
    else
      begin
        update RI_REGISTRO_ALERTAS
        set estado='E'
        where numero_alerta=pn_numero_alerta;
      exception when others then
          Pv_error:='PK_PREVENCION_LAVADO.P_GUARDAR_ALERTAS <br> Error al momento de eliminar el riesgo. ' || sqlerrm;
          return;
      end;
    end if;
  END P_GUARDAR_ALERTAS;

  --=============================================
  --=============================================
  PROCEDURE P_CONSULTA_REG_ALERTAS(Pd_fecha_inicial        in date,
                                   Pd_fecha_final          in date,
                                   C_CONSULTA              out ref_cursor,
                                   PV_ERROR                OUT varchar2)
  IS
  BEGIN

            OPEN C_CONSULTA FOR
            select ra.*,
            (select descripcion from RI_ALERTA_TIPO_PERSONA where codigo_tipo_persona=ra.codigo_tipo_persona) desc_tipo_persona,
            (SELECT descripcion FROM RI_ALERTAS where codigo_tipo_persona=ra.codigo_tipo_persona and codigo_alerta=ra.codigo_alerta) desc_alerta
            from RI_REGISTRO_ALERTAS ra
            where trunc(fecha_sistema) between pd_fecha_inicial and pd_fecha_final
            and ESTADO='N'
            order by ra.codigo_tipo_persona, fecha_sistema,numero_alerta;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONSULTA_REG_ALERTAS- Error general: ' || sqlerrm;
        return;
  END P_CONSULTA_REG_ALERTAS;

  --=============================================
  --=============================================
  PROCEDURE P_GRABA_DILIGENCIA(pn_numero_alerta        in number,
                               pn_codigo_usuario       in number,
                               Pv_observac_diligencia  in varchar2,
                               PV_ERROR                OUT varchar2)
  IS
  BEGIN
        update RI_REGISTRO_ALERTAS
        set estado='D',
        fecha_diligencia=sysdate,
        OBSERVAC_DILIGENCIA=Pv_observac_diligencia,
        USUARIO_DILIGENCIA=pn_codigo_usuario
        where numero_alerta=pn_numero_alerta;
  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_GRABA_DILIGENCIA- Error general: ' || sqlerrm;
        return;
  END P_GRABA_DILIGENCIA;

  --=============================================
  --=============================================
  PROCEDURE P_CONSULTA_ALERTAS_DILEG(Pd_fecha_inicial        in date,
                                    Pd_fecha_final          in date,
                                    C_CONSULTA              out ref_cursor,
                                    PV_ERROR                OUT varchar2)
  IS
  BEGIN

            OPEN C_CONSULTA FOR
            select ra.*,
            (select descripcion from RI_ALERTA_TIPO_PERSONA where codigo_tipo_persona=ra.codigo_tipo_persona) desc_tipo_persona,
            (SELECT descripcion FROM RI_ALERTAS where codigo_tipo_persona=ra.codigo_tipo_persona and codigo_alerta=ra.codigo_alerta) desc_alerta
            from RI_REGISTRO_ALERTAS ra
            where trunc(fecha_diligencia) between pd_fecha_inicial and pd_fecha_final
            and ESTADO='D'
            order by ra.codigo_tipo_persona, fecha_sistema,numero_alerta;

  EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_PREVENCION_LAVADO.P_CONSULTA_REG_ALERTAS- Error general: ' || sqlerrm;
        return;
  END P_CONSULTA_ALERTAS_DILEG;

  --=============================================
  --=============================================

  PROCEDURE P_MANTENIMIENTO_ALERTAS(pv_accion                   in varchar2,
                                    pn_codigo_tipo_persona      in number,
                                    pn_codigo_alerta            in number,
                                    pv_descripcion              in varchar2,
                                    Pv_error                    out Varchar2)
  IS
      ln_secuencia                number := 0;
      ln_existe                   number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then

       begin
          select count(*)
          into ln_existe
          from RI_ALERTAS
          where codigo_alerta=pn_codigo_alerta
          and codigo_tipo_persona=pn_codigo_tipo_persona;
        exception when others then
          Pv_error:= 'PK_PREVENCION_LAVADO.P_MANTENIMIENTO_ALERTAS <br> Error al momento de Buscar la alerta. ' || sqlerrm;
          return;
        end;

        if ln_existe=0 then --ingresamos la informacion de Riesgos
            begin
              select max(codigo_alerta)+1
              into ln_secuencia
              from RI_ALERTAS
              where codigo_tipo_persona=pn_codigo_tipo_persona;
            exception when others then
              Pv_error:= 'PK_PREVENCION_LAVADO.P_MANTENIMIENTO_ALERTAS <br> Error al momento de Obtener la secuencia del Riesgo. ' || sqlerrm;
              return;
            end;

            begin
              insert into RI_ALERTAS
              values(pn_codigo_tipo_persona, --
                     ln_secuencia, -- numero de alerta,
                     pv_descripcion);
            exception when others then
              Pv_error:='PK_PREVENCION_LAVADO.P_MANTENIMIENTO_ALERTAS <br> Error al momento de guardar el riesgo. ' || sqlerrm;
              return;
            end;
        else
          begin
            update RI_ALERTAS
            set descripcion=pv_descripcion
            where codigo_alerta=pn_codigo_alerta
            and codigo_tipo_persona=pn_codigo_tipo_persona;
          exception when others then
              Pv_error:='PK_PREVENCION_LAVADO.P_MANTENIMIENTO_ALERTAS <br> Error al momento de actualizar la alerta. ' || sqlerrm;
              return;
          end;
        end if;
    else
      begin
        delete RI_ALERTAS
        where codigo_alerta=pn_codigo_alerta
        and codigo_tipo_persona=pn_codigo_tipo_persona;
      exception when others then
        Pv_error:='PK_PREVENCION_LAVADO.P_MANTENIMIENTO_ALERTAS <br> Error al momento de eliminar el riesgo. ' || sqlerrm;
        return;
      end;
    end if;
  END P_MANTENIMIENTO_ALERTAS;

  --=============================================
  --=============================================
  PROCEDURE P_DATOS_SOCIO(pn_codigo_persona   in number,
                          C_DATOS             out ref_cursor,
                          pv_error            out varchar2)
  IS
  BEGIN
    OPEN C_DATOS FOR
      select pp.numero_identificacion, pp.codigo_agencia, suc.descripcion descripcion_sucursal, f_nombre_socio(pp.codigo_persona) nombre_socio
      from vimacoop.pers_personas pp
      inner join sifv_sucursales suc on suc.codigo_sucursal = pp.codigo_agencia
      where codigo_persona=pn_codigo_persona;
    
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Exception BD: DATOS SOCIO: ' || sqlerrm;
  END P_DATOS_SOCIO;

  --=============================================
  --=============================================
  PROCEDURE P_GUARDA_SOCIOS_RESTRIC_ACRED(pv_accion                 in varchar2,
                                          pn_codigo_persona         in number,
                                          pv_acta_numero            in varchar2,
                                          pd_fecha_acta             in date,
                                          pv_resolucion             in varchar2,
                                          pn_monto                  in number,
                                          pv_tipo_cupo              in varchar2,
                                          pv_estado                 in varchar2,
                                          pn_codigo_empresa         in number,
                                          pn_codigo_agencia         in number,
                                          pn_codigo_sucursal        in number,
                                          pn_codigo_usuario         in number,
                                          pv_nombre_maquina         in varchar2,
                                          pn_codigo_restric_acred   in out number,
                                          pv_error                  out varchar2)
  IS
       ln_codigo_restric_acred    number:=0;
       ln_existe                  number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      select count(*)
      into ln_existe 
      from RI_SOCIOS_RESTRICCION_ACREDITACIONES
      where codigo_restric_acred = pn_codigo_restric_acred;
      
      if ln_existe = 0 then
        begin
          select nvl(max(codigo_restric_acred),0)+1
          into ln_codigo_restric_acred
          from RI_SOCIOS_RESTRICCION_ACREDITACIONES;
          
          insert into RI_SOCIOS_RESTRICCION_ACREDITACIONES
          values(ln_codigo_restric_acred,-- NUMBER not null,
                 pn_codigo_persona,--       NUMBER(13),
                 pv_acta_numero,--          VARCHAR2(20) not null,
                 pd_fecha_acta,--           DATE,
                 pv_resolucion,--           VARCHAR2(300),
                 pn_monto,--                NUMBER(16,2),
                 pv_tipo_cupo,--            VARCHAR2(2),
                 pv_estado,--               VARCHAR2(1),
                 sysdate,-- fecha_registro       DATE,
                 pn_codigo_empresa,--      NUMBER(4),
                 pn_codigo_agencia,--       NUMBER(4),
                 pn_codigo_sucursal,--      NUMBER(4),
                 pn_codigo_usuario,--       NUMBER(5),
                 pv_nombre_maquina --       VARCHAR2(200)
                 );
          pn_codigo_restric_acred:=ln_codigo_restric_acred;
        exception when others then
          pv_error:= 'Exception BD: Insert Socios Restricciones Acreditaciones: ' || sqlerrm;
          return;
        end;       
      else
        begin
          update RI_SOCIOS_RESTRICCION_ACREDITACIONES
          set acta_numero = pv_acta_numero,--          VARCHAR2(20) not null,
              fecha_acta = pd_fecha_acta,--           DATE,
              resolucion = pv_resolucion,--           VARCHAR2(300),
              monto = pn_monto,--                NUMBER(16,2),
              tipo_cupo = pv_tipo_cupo,--            VARCHAR2(2),
              estado = pv_estado,--               VARCHAR2(1),
              fecha_registro = sysdate,
              codigo_empresa = pn_codigo_empresa,--      NUMBER(4),
              codigo_agencia = pn_codigo_agencia,--       NUMBER(4),
              codigo_sucursal = pn_codigo_sucursal,--      NUMBER(4),
              codigo_usuario = pn_codigo_usuario,--       NUMBER(5),
              nombre_maquina = pv_nombre_maquina
          where codigo_restric_acred = pn_codigo_restric_acred;
        exception when others then
          pv_error:= 'Exception BD: Update Socios Restricciones Acreditaciones: ' || sqlerrm;
          return;
        end;
      end if;       
    else
      begin
        update RI_SOCIOS_RESTRICCION_ACREDITACIONES
        set estado = pv_estado,--               VARCHAR2(1),
            fecha_registro = sysdate,
            codigo_empresa = pn_codigo_empresa,--      NUMBER(4),
            codigo_agencia = pn_codigo_agencia,--       NUMBER(4),
            codigo_sucursal = pn_codigo_sucursal,--      NUMBER(4),
            codigo_usuario = pn_codigo_usuario,--       NUMBER(5),
            nombre_maquina = pv_nombre_maquina
        where codigo_restric_acred = pn_codigo_restric_acred;
      exception when others then
        pv_error:= 'Exception BD: Delete Socios Restricciones Acreditaciones: ' || sqlerrm;
        return;
      end;
    end if;       
  EXCEPTION WHEN OTHERS THEN 
    pv_error:= 'Exception BD: GUARDAR SOCIOS RESTRICCIONES ACREDITACIONES: ' || sqlerrm; 
  END P_GUARDA_SOCIOS_RESTRIC_ACRED;

  --=============================================
  --=============================================
  PROCEDURE P_BUSQUEDA_SOCIOS_RESTRICCIONES(pv_tipo_busqueda    in varchar2,
                                            pv_param_varchar    in varchar2,
                                            pn_param_number     in number,
                                            pd_fecha_inicial    in date,
                                            pd_fecha_final      in date,
                                            C_SOCIOS_RES        out ref_cursor,
                                            pv_error            out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'TO' then
      OPEN C_SOCIOS_RES FOR
      select ra.codigo_restric_acred,
             ra.codigo_persona,
             f_nombre_socio(pp.codigo_persona) nombre_socio,
             pp.numero_identificacion,
             (select ss.descripcion 
             from sifv_sucursales ss
             where ss.codigo_sucursal = pp.codigo_agencia) descripcion_sucursal,
             ra.acta_numero, 
             ra.fecha_acta,
             ra.resolucion,
             ra.monto,
             ra.tipo_cupo,
               (case when ra.tipo_cupo = 'ME' then 'MENSUAL'
                    when ra.tipo_cupo = 'AN' then 'ANUAL' 
                      else 'NO DEFINIDO' end) descrip_cupo,
             ra.estado
      from RI_SOCIOS_RESTRICCION_ACREDITACIONES ra
      inner join vimacoop.pers_personas pp on pp.codigo_persona = ra.codigo_persona
      order by ra.fecha_registro;
    end if;
    
    if pv_tipo_busqueda = 'CE' then
      OPEN C_SOCIOS_RES FOR
        select ra.codigo_restric_acred,
               ra.codigo_persona,
               f_nombre_socio(pp.codigo_persona) nombre_socio,
               pp.numero_identificacion,
               (select ss.descripcion 
               from sifv_sucursales ss
               where ss.codigo_sucursal = pp.codigo_agencia) descripcion_sucursal,
               ra.acta_numero, 
               ra.fecha_acta,
               ra.resolucion,
               ra.monto,
               ra.tipo_cupo,
               (case when ra.tipo_cupo = 'ME' then 'MENSUAL'
                    when ra.tipo_cupo = 'AN' then 'ANUAL' 
                      else 'NO DEFINIDO' end) descrip_cupo,
               ra.estado
        from RI_SOCIOS_RESTRICCION_ACREDITACIONES ra
        inner join vimacoop.pers_personas pp on pp.codigo_persona = ra.codigo_persona
        where pp.numero_identificacion = pv_param_varchar
        order by ra.fecha_registro;
    end if;
    
    if pv_tipo_busqueda = 'SO' then
      OPEN C_SOCIOS_RES FOR
        select ra.codigo_restric_acred,
               ra.codigo_persona,
               f_nombre_socio(pp.codigo_persona) nombre_socio,
               pp.numero_identificacion,
               (select ss.descripcion 
               from sifv_sucursales ss
               where ss.codigo_sucursal = pp.codigo_agencia) descripcion_sucursal,
               ra.acta_numero, 
               ra.fecha_acta,
               ra.resolucion,
               ra.monto,
               ra.tipo_cupo,
               (case when ra.tipo_cupo = 'ME' then 'MENSUAL'
                    when ra.tipo_cupo = 'AN' then 'ANUAL' 
                      else 'NO DEFINIDO' end) descrip_cupo,
               ra.estado
        from RI_SOCIOS_RESTRICCION_ACREDITACIONES ra
        inner join vimacoop.pers_personas pp on pp.codigo_persona = ra.codigo_persona
        where pp.codigo_persona = pn_param_number
        order by ra.fecha_registro;
    end if;
    
    if pv_tipo_busqueda = 'FE' then
      OPEN C_SOCIOS_RES FOR
        select ra.codigo_restric_acred,
               ra.codigo_persona,
               f_nombre_socio(pp.codigo_persona) nombre_socio,
               pp.numero_identificacion,
               (select ss.descripcion 
               from sifv_sucursales ss
               where ss.codigo_sucursal = pp.codigo_agencia) descripcion_sucursal,
               ra.acta_numero, 
               ra.fecha_acta,
               ra.resolucion,
               ra.monto,
               ra.tipo_cupo,
               (case when ra.tipo_cupo = 'ME' then 'MENSUAL'
                    when ra.tipo_cupo = 'AN' then 'ANUAL' 
                      else 'NO DEFINIDO' end) descrip_cupo,
               ra.estado
        from RI_SOCIOS_RESTRICCION_ACREDITACIONES ra
        inner join vimacoop.pers_personas pp on pp.codigo_persona = ra.codigo_persona
        where trunc(ra.fecha_registro) between pd_fecha_inicial and pd_fecha_final
        order by ra.fecha_registro;
    end if;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Exception BD: BUSQUEDA SOCIO RESTRICCIONES: ' || sqlerrm;
  END P_BUSQUEDA_SOCIOS_RESTRICCIONES;

END PK_PREVENCION_LAVADO;
/
