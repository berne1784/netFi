create or replace FUNCTION F_SOAP_CIERRE_CISNERGIA_LOJA (PN_VALOR_CIERRE    IN NUMBER,
                                                         PN_SECUENCIA_PAGO  IN NUMBER,
                                                         PN_FECHA_CIERRE IN VARCHAR2) 
return varchar2 is
  req        UTL_HTTP.req := NULL;
  resp       UTL_HTTP.resp := NULL;
  LV_mensajesalida    VARCHAR2(32000);
  reqXML     VARCHAR2(32760);
  fecActual date:=sysdate;
  codTran   varchar2(5):='10304';
BEGIN
    reqXML := '<?xml version="1.0" encoding="utf-8"?>
              <soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:tem="http://tempuri.org/">
                <soapenv:Header/>
                <soapenv:Body>
                <tem:Execute>
                <tem:data><![CDATA[
                <ExtremeMsg>
                <Header>
                <HField name="TraceId" value="0" type="i64"/>
                        <HField name="EntityId" value="1" type="i16"/>
                        <HField name="EntityIdDest" value="1" type="i16"/>
                        <HField name="ChannelId" value="2" type="i16"/>
                        <HField name="RealDate" value="20220803 11:08:46.932" type="d"/>
                        <HField name="TerminalSeq" value="0" type="i64"/>
                        <HField name="MsgType" value="1" type="i16"/>
                        <HField name="TrnCode" value="'||codTran||'"/>
                        <HField name="ValueTrn" value="0" type="f"/>
                        <HField name="BussDate" value="20220803" type="d"/>
                        <HField name="RetCode" value="1" type="i32"/>
                        <HField name="Reverse" value="0" type="b"/>
                </Header>
                <Data>
                    <DField name="TypeServiceCore" value="2000" />
                    <DField name="TypeService" value="4000" />                   
                    <DField name="sSecuenciaPago" value="'||PN_SECUENCIA_PAGO||'" />                    
                    <DField name="sValorCierre" value="'||PN_VALOR_CIERRE||'" />
                    <DField name="sFechaCierre" value="'||PN_FECHA_CIERRE||'" />
                    </Data>
                </ExtremeMsg>
                ]]>
                </tem:data>
                </tem:Execute>
                </soapenv:Body>
                </soapenv:Envelope>';
               req := UTL_HTTP.begin_request('http://srv-mediator.coopcrea.fin.ec:5673/ExtremeMediatorWCF/Service',
                                'POST',
                                'HTTP/1.1');
              /*El contenido que enviamos es XML: */
                  UTL_HTTP.set_header(req, 'Content-Type', 'text/xml');
            
              /*Indicamos en el header el tamano del mensaje enviado: */
                  UTL_HTTP.set_header(req, 'Content-Length', Length(reqXML));
            
              /*Establecemos el SOAPAction a invocar: */
                UTL_HTTP.set_header(req, 'SOAPAction', 'http://tempuri.org/IService1/Execute');
                 -- UTL_HTTP.set_header(req, 'SOAPAction', 'http://tempuri.org/CierreCaja');
            
              /*Escribimos el body del request */
                  UTL_HTTP.write_text(req, reqXML);
            
              /*Obtenemos la respuesta */
                  resp := UTL_HTTP.get_response(req);
            
              /*Cargamos en la variable LV_mensajesalida la devolucion del servidor */
                  UTL_HTTP.read_text(resp, LV_mensajesalida);
            
              /*Finalizamos la conexion HTTP */
                  UTL_HTTP.end_response(resp);                  
            
                  RETURN LV_mensajesalida;                  

EXCEPTION
    WHEN UTL_HTTP.end_of_body THEN
      UTL_HTTP.end_response(resp);
END F_SOAP_CIERRE_CISNERGIA_LOJA;