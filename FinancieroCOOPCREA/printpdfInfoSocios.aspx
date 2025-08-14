<%@ Page Language="C#" AutoEventWireup="true" CodeFile="printpdfInfoSocios.aspx.cs" Inherits="printpdfInfoSocios" UICulture="es" Culture="es-MX" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <table>
            <tr>
                <td style="text-align: center; font-size: large; font-weight: bold;" colspan="4">
                    <asp:Label ID="Label0" runat="server" Text=""></asp:Label>
                </td>
            </tr>        
        </table>


        <table style="width:100%;" runat="server" id="tcabeza">            
            <tr>           
            
                <td style="font-size: large; font-weight: bold;" colspan="4">

                    
                    Solicitud de Ingreso # <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                </td>
            </tr>

        </table>

                <table style="width:100%;" runat="server"  id="ttorax" cellpadding="1" >
                         
                        <tr>
                            <td>                    
                                Numero de Archivo:     
                            </td>

                            <td>
                                
                                <asp:Label ID="Label2" runat="server" Text=""></asp:Label>
                                
                            </td>
                            
                            <td></td>
                            <td></td>                      
                        </tr>

                        <tr>
                            <td>                            
                                Codigo del Socio:
                            </td>

                            <td>
                                <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
                            </td>
                             <td></td>
                            <td></td> 
                                                      
                        </tr>

                        <tr>
                            <td>                            
                                Tipo de Persona:
                            </td>

                            <td>
                                <asp:Label ID="Label4" runat="server" Text=""></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Clase de Persona:
                            </td>

                            <td>
                                <asp:Label ID="Label5" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                         <tr>
                            <td>                            
                                Sucursal:
                            </td>

                            <td>
                                <asp:Label ID="Label6" runat="server" Text=""></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Agencia:
                            </td>

                            <td>
                                <asp:Label ID="Label7" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                         <tr>
                            <td>                            
                                Nombres del Socio:
                            </td>

                            <td colspan="3">
                                <asp:Label ID="Label8" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                <asp:Label ID="Label27" runat="server" Text="Representante:"></asp:Label>
                            </td>

                            <td colspan="3">
                                <asp:Label ID="Label9" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                Tipo de identificacion:
                            </td>

                            <td>
                                <asp:Label ID="Label10" runat="server" Text=""></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Numero de identificacion:
                            </td>

                            <td>
                                <asp:Label ID="Label11" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                Lugar y Fecha de Nacimiento:
                            </td>

                            <td colspan="2">
                                <asp:Label ID="Label12" runat="server" Text=""></asp:Label>
                            </td> 
                            
                            <td>
                                <asp:Label ID="Label13" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                Estado Civil:
                            </td>

                            <td>
                                <asp:Label ID="Label14" runat="server" Text=""></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Genero:
                            </td>

                            <td>
                                <asp:Label ID="Label15" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>
                    </table>


                      <table style="width:100%;" runat="server" id="ttoraxJ"> 
                      
                        
                               
                        <tr>                            
                            <td>                            
                                Numero de Archivo:
                            </td>

                            <td>
                                <asp:Label ID="Label2_" runat="server"></asp:Label>
                            </td>
                            
                            <td></td>
                            <td></td>                      
                        </tr>

                        <tr>
                            <td>                            
                                Codigo del Socio:
                            </td>

                            <td>
                                <asp:Label ID="Label3_" runat="server"></asp:Label>
                            </td>
                             <td></td>
                            <td></td> 
                                                      
                        </tr>

                        <tr>
                            <td>                            
                                Tipo de Persona:
                            </td>

                            <td>
                                <asp:Label ID="Label4_" runat="server"></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Clase de Persona:
                            </td>

                            <td>
                                <asp:Label ID="Label5_" runat="server"></asp:Label>
                            </td>                            
                        </tr>

                         <tr>
                            <td>                            
                                Sucursal:
                            </td>

                            <td>
                                <asp:Label ID="Label6_" runat="server"></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Agencia:
                            </td>

                            <td>
                                <asp:Label ID="Label7_" runat="server"></asp:Label>
                            </td>                            
                        </tr>

                         <tr>
                            <td>                            
                                Nombres del Socio:
                            </td>

                            <td colspan="3">
                                <asp:Label ID="Label8_" runat="server"></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                <asp:Label ID="Label35" runat="server" Text="Representante:"></asp:Label>
                            </td>

                            <td colspan="3">
                                <asp:Label ID="Label9_" runat="server"></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                Tipo de identificacion:
                            </td>

                            <td>
                                <asp:Label ID="Label10_" runat="server"></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Numero de identificacion:
                            </td>

                            <td>
                                <asp:Label ID="Label11_" runat="server"></asp:Label>
                            </td>                            
                        </tr>                      
                      
                    </table>


                        <table style="width:100%;" runat="server" id="tabdomen">

                         <tr>
                            <td>                            
                                Ocupacion:
                            </td>

                            <td>
                                <asp:Label ID="Label16" runat="server" Text=""></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Profesion:
                            </td>

                            <td>
                                <asp:Label ID="Label17" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                Domicilio:
                            </td>

                            <td>
                                <asp:Label ID="Label18" runat="server" Text=""></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Sector:
                            </td>

                            <td>
                                <asp:Label ID="Label19" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                Calles:
                            </td>

                            <td colspan="3">
                                <asp:Label ID="Label20" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td>                            
                                Telefonos:
                            </td>

                            <td>
                                <asp:Label ID="Label21" runat="server" Text=""></asp:Label>
                            </td>                            
                        
                            <td>                            
                                Celular:
                            </td>

                            <td>
                                <asp:Label ID="Label22" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                         <tr>
                            <td>                            
                                Nota:
                            </td>

                            <td colspan="3">
                                <asp:Label ID="Label23" runat="server" Text=""></asp:Label>
                            </td>                            
                        </tr>

                        <tr>
                            <td colspan="4">
                                Me comprometo a acatar los Estatutos y Reglamentos de la <asp:Label ID="Label24" runat="server" Text=""></asp:Label>
                            </td>                                                       
                        </tr>

                        <tr>
                            <td colspan="4">
                                En caso de fallecimiento declaro mi voluntad, en que los haberes que tengo en la cooperativa se entreguen a las siguientes personas que describo a continuacion:
                            </td>                                                       
                        </tr>

                        <tr>
                            <td colspan="2" style="text-align: right;">
                                1.- ...................................,
                            </td>

                            <td colspan="2" style="text-align: left;" >
                                Parentesco: ...................................
                            </td>                                                        
                        </tr>

                         <tr>
                            <td colspan="2" style="text-align: right;">
                                2.- ...................................,
                            </td>

                            <td colspan="2" style="text-align: left;">
                                Parentesco: ...................................
                            </td>                                                        
                        </tr>

                        <tr>
                            <td></td>
                            <td></td>
                             <td></td>
                            <td></td>
                        </tr>

                           <tr>
                                <td style="text-align: center;" colspan="2">
                                   ...................................,
                                </td>

                                 <td style="text-align: center;" colspan="2">
                                   ...................................,
                                </td>
                            </tr>

                            <tr>
                                <td style="text-align: center;" colspan="2">
                                   Firma del Solicitante
                                   
                                </td>

                                 <td style="text-align: center; border-top: 1px;" colspan="2">
                                   Firma Representante
                                </td>
                            </tr>


                             <tr>
                                <td style="text-align: center;" colspan="2">                                   
                                   <asp:Label ID="Label25" runat="server" Text=""></asp:Label>
                                </td>  
                                
                                <td>
                                </td> 
                                
                                 <td>
                                </td>                             
                            </tr>


                             <tr>
                                <td style="text-align: center" colspan="2">
                                   ...................................,
                                </td>
                                <td>
                                </td>
                                 <td>
                                </td> 
                            </tr>

                            <tr>
                                <td style="text-align: center" colspan="2">
                                   Firma del Representante 2                                   
                                </td>
                                <td>                                
                                </td>
                                 <td>
                                </td>                      
                            </tr>

                             <tr>
                                <td style="text-align: center" colspan="2">
                                   ...................................,
                                </td>

                                 <td style="text-align: center" colspan="2">
                                   ...................................,
                                </td>
                            </tr>

                            <tr>
                                <td style="text-align: center" colspan="2">
                                   Presidente de Cons. Administracion
                                </td>

                                 <td style="text-align: center; border-top: 1px;" colspan="2">
                                   Secretaria
                                </td>
                            </tr>

                            <tr>
                                <td style="text-align: center;" colspan="4">
                                   Lugar y Fecha:
                                
                                   <asp:Label ID="Label26" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>

                    

        </table>




    <div style="text-align: right">
    
        <asp:Label ID="lblMensa" runat="server"></asp:Label>
    
    </div>
    </form>
</body>
</html>
