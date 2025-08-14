<%@ Page Language="C#" AutoEventWireup="true" CodeFile="concepimprimir.aspx.cs" Inherits="Impresiones_concepimprimir" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>

</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table style="width:100%; height: 563px;">
            <tr>
                <td  colspan="8">
                    <span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-weight: 700; font-style: normal; text-decoration: none; text-align: left;">FORMULARIO DE DECLARACION DE ORIGEN LICITO DE RECURSOS EN OPERACIONES O TRANSACCIONES EN EFECTIVO IGUALES O SUPERIORES A USD $10.000 O SU EQUIVALENTE EN OTRAS MONEDAS</span></td>
            </tr>
            <tr>
                <td  colspan="8">
                    <table style="width:100%; margin-top: 0px;">
                        <tr>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" style="font-weight: 700; font-size: 8pt;" Text="1.-  IDENTIFICACION DEL TITULAR DE LA TRANSACCION DEL ORIGEN Y DESTINO DE LOS FONDOS"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="auto-style1" colspan="4" >
                    <span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Nombre o Razon Social</strong></span></td>
                <td colspan="4"  >
                    <span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>CC/CI/RUC/Pasaporte</strong></span></td>
            </tr>
            <tr>
                <td class="auto-style1" colspan="4" >
                    <asp:Label ID="lblNombreRazonSocial" runat="server" Font-Size="XX-Small" Text="NombreRazonSocial"></asp:Label>
                </td>
                <td colspan="4"  >
                    <asp:Label ID="lblCedulaRuc" runat="server" Font-Size="XX-Small" Text="CedulaRuc"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style1" colspan="4"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Actividad Economica o Profesion</strong></span></td>
                <td colspan="4" style="font-weight: 700"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Nombre del Representante Lega</strong>l</span></td>
            </tr>
            <tr>
                <td  colspan="4" class="auto-style1"><asp:Label ID="lblActEco" runat="server" Text="ActEconomica" Font-Size="XX-Small"></asp:Label></td>
                <td  colspan="4">
                    <asp:Label ID="lblRepLegal" runat="server" Text="Representante" Font-Size="XX-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style1"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Ciudad</strong></span></td>
                <td colspan="3" class="auto-style1"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Direccion</strong></span></td>
                <td class="auto-style1" colspan="3">
                    <span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Telefonos</strong></span></td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:Label ID="lblciudad" runat="server" Font-Size="XX-Small" Text="ciudad"></asp:Label>
                </td>
                <td class="auto-style2" colspan="3">
                    <asp:Label ID="lbldireccion" runat="server" Font-Size="XX-Small" Text="direccion"></asp:Label>
                </td>
                <td class="auto-style2" colspan="3">
                    <asp:Label ID="lblTelefonos" runat="server" Font-Size="XX-Small" Text="telefonos"></asp:Label>
                </td>
                <td class="auto-style2"></td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:700;font-style:normal;text-decoration:none;">2.- IDENTIFICACION DE QUIEN REALIZA LA TRANSACCION</span></td>
            </tr>
            <tr>
                <td  colspan="4"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Nombre o Razon Social</strong></span></td>
                <td  colspan="4">
                    <span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>CC/CI/RUC/Pasaporte</strong></span></td>
            </tr>
            <tr>
                <td  colspan="4">
                    <asp:Label ID="lblRazonSocial2" runat="server" Font-Size="XX-Small" Text="NombreRazonSocial"></asp:Label>
                </td>
                <td  colspan="4">
                    <asp:Label ID="lblCedulaRuc2" runat="server" Font-Size="XX-Small" Text="CedulaRuc2"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  colspan="4"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Actividad Economica o Profesion</strong></span></td>
                <td  colspan="4"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Nombre del Representante Lega</strong>l</span></td>
            </tr>
            <tr>
                <td  colspan="4">
                    <asp:Label ID="lblActEco2" runat="server" Text="ActEconomica2" Font-Size="XX-Small"></asp:Label>
                </td>
                <td  colspan="4">
                    <asp:Label ID="lblRepresentante2" runat="server" Text="Representante" Font-Size="XX-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style1"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Ciudad</strong></span></td>
                <td colspan="3" class="auto-style1"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Direccion</strong></span></td>
                <td class="auto-style1" colspan="3">
                    <span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Telefonos</strong></span></td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style6">
                    <asp:Label ID="lblciudad2" runat="server" Font-Size="XX-Small" Text="ciudad2"></asp:Label>
                </td>
                <td class="auto-style5" colspan="3">
                    <asp:Label ID="lbldireccion2" runat="server" Font-Size="XX-Small" Text="direccion2"></asp:Label>
                </td>
                <td class="auto-style5" colspan="3">
                    <asp:Label ID="lbltelefonos2" runat="server" Font-Size="XX-Small" Text="telefonos2"></asp:Label>
                </td>
                <td class="auto-style5"></td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:700;font-style:normal;text-decoration:none;">3.- IDENTIFICACION DEL LA TRANSACCION</span></td>
            </tr>
            <tr>
                <td  colspan="3"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Monto</strong></span></td>
                <td  colspan="2"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Tipo</strong></span></td>
                <td  colspan="3"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;"><strong>Nro.Cuenta</strong></span></td>
            </tr>
            <tr>
                <td  colspan="3">
                    <asp:Label ID="lblmonto" runat="server" Font-Size="XX-Small" Text="monto"></asp:Label>
                </td>
                <td  colspan="2">
                    <asp:Label ID="lbltipo" runat="server" Font-Size="XX-Small" Text="Label"></asp:Label>
                </td>
                <td  colspan="3">
                    <asp:Label ID="lblNroCuenta" runat="server" Font-Size="XX-Small" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  colspan="2"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;">Tipo Cta. en que se Realiza Deposito :</span></td>
                <td  colspan="2">
                    <asp:Label ID="lblTipoCuenta" runat="server" Font-Size="XX-Small" Text="CtaTipo"></asp:Label>
                </td>
                <td  colspan="2"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;">Otros Especificar :</span></td>
                <td  colspan="2">
                    <asp:Label ID="lblOtros" runat="server" Font-Size="XX-Small" Text="Otros"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;">LOS FONDOS DE LA PRESENTE TRANSACCION PROVIENEN DE:</span></td>
            </tr>
            <tr>
                <td  colspan="8" aria-required="False" class="auto-style1">
                    <asp:Label ID="lblProviene" runat="server" Font-Size="XX-Small" Height="40px" 
                        Text="Proviene" Width="1039px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:400;font-style:normal;text-decoration:none;">LOS FONDOS DE LA PRESENTE TRANSACCION SERAN UTILIZADOS EN:</span></td>
            </tr>
            <tr>
                <td  colspan="8">
                    <asp:Label ID="lblSeraUtilizado" runat="server" Font-Size="XX-Small" Height="50px" Text="SeraUtilizado" Width="900px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:700;font-style:normal;text-decoration:none;">4.- DECLARACION DE ORIGEN LICITUD DE RECURSOS</span></td>
            </tr>
            <tr>
                <td  colspan="8" class="auto-style1"><span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-style: normal; text-decoration: none; text-align: justify;">Declaracion de origen de licitos de recusos.&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; Declaro bajo juramento que el origen de los fondos que recibo de la COAC 
                    CREA LTDA., es licito y conocedor (a) de las penas de perjurio, declaro bajo juramento que los fondos que recibo de la Cooperativa de Ahorro y Credito Profuturo Ltda. No seran destibados a la realizacion o financiamiento de ninguna actividad ilicita</span><span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-weight: 700; font-style: normal; text-decoration: none; text-align: justify;">. </span></td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:700;font-style:normal;text-decoration:none;">5.- AUTORIZACION</span></td>
            </tr>
            <tr>
                <td  colspan="8" class="auto-style1"><span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-style: normal; text-decoration: none;">
                    Conocedor (a) de las disposiciones de la ley para Reprimir el Lavado de Activos, 
                    autorizo expresamente a la COAC CREA LTDA.,&nbsp; a 
                    realizar los analisis y verificaciones que considere necesarios; asi como las 
                    autoridades competentes en caso de llegar a determinar la existencia de 
                    operaciones y/o transacciones inusuales en injustificadas. En virtud de lo 
                    autorizado renuncio a instaurar por este motivo cualquier tipo de accion civil, 
                    penal o administrativa en contra de la COAC CREA LTDA.</span></td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family:Times New Roman;color:#000000;font-size:8pt;font-weight:700;font-style:normal;text-decoration:none;">SOCIO</span></td>
            </tr>
            <tr>
                <td  colspan="4" style="text-align: center">
                    <asp:Label ID="Label3" runat="server" Text="_____________________"></asp:Label>
                </td>
                <td  colspan="4" style="text-align: center">
                    <asp:Label ID="Label4" runat="server" Text="__________________________"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  colspan="4" style="text-align: center"><span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-style: normal; text-decoration: none;">Firma del socio o persona que realiza<br />
                    la transacion y completa el formulario</span></td>
                <td  colspan="4" style="text-align: center"><span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-style: normal; text-decoration: none;">Lugar y fecha</span></td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-style: normal; text-decoration: none;">Nombre : _____________________________________________</span></td>
            </tr>
            <tr>
                <td  colspan="8"><span style="font-family: Times New Roman; color: #000000; font-size: 8pt; font-style: normal; text-decoration: none;">C.I. :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; _____________________________________________</span></td>
            </tr>
            <tr>
                <td  colspan="8">
                    <asp:Label ID="Label5" runat="server" Font-Size="XX-Small" Height="31px" 
                        Text="Nota:                                                                                                   Esta dclaracion de origen de licito de recursos es provista por la Unidad de Analisis Financiero (UAF) y su suscripcion es obligatoria para todos los socios que realicen operaciones o transacciones en efectivo iguales o superiores a diezmil dolares de los Estados Unidos de America o sus equivalentes en otras monedas." 
                        Width="1024px"></asp:Label>
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
