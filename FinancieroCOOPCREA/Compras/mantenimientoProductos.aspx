<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="mantenimientoProductos.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
       
        .aclave
        {
            width: 30px;
        }
       
        .style2
        {
            font-weight: bold;
            width: 192px;
            font-size: 10px;
        }
        
        .fondor
        {
            background-color:#99A9B3;           
        }
        
         .itemMenuSelec
        {    
                   
        color:#ffffff;
        } 
        
        .itemMenuSelec:hover
        {         
        background-color: #F3F781;           
        color:#000000;
        } 
        
       
    </style>

    

</asp:Content>




<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
  
  <asp:ScriptManager ID="ScriptManager1" runat="server">
             </asp:ScriptManager>

    <table>
        <tr>
            <td>
               
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0">
                    <asp:TabPanel runat="server" HeaderText="DATOS" ID="TabPanel1">
                        <HeaderTemplate>
                             DATOS   
                        </HeaderTemplate>

                        <ContentTemplate>
                            <table class="fondor">
                                <tr>
                                <td>
            

                                        <fieldset class="fieldSetAperturaCaja">
                                        <legend class="etiquetaCabeceraFormulario">MANTENIMIENTO DE PRODUCTOS</legend>
                
                                            <table class="popUpDesgloceEfectivo">
                                            <tr>
                                                <td class="style2">
                                                    FORMATO DEL CÓDIGO:
                                                </td>
                       
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtRazSoc" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                
                                                        CssClass="configuracionControles"></asp:TextBox>
                        
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    código Producto:
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtRep" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Código Referencia:
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox1" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Descripción:
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox2" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Unidad de Medida: 
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox3" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Código del grupo:
                                                </td>
                                                <td class="aclave">
                                                    <asp:TextBox ID="txtCodSoc" 
                                                        runat="server" 
                                                        Width="40px"                                
                                                        Font-Bold="True" 
                                                        ReadOnly="True"
                                                        CssClass="configuracionControles"></asp:TextBox>
                        
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TextBox4" 
                                                        runat="server" 
                                                        Width="155px"                                
                                                        Font-Bold="True"                                
                                                        CssClass="configuracionControles"></asp:TextBox>
                        
                                                </td>                     
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Teléfono:
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox5" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Cta. Contab. Invent:
                                                </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="DropDownList6" runat="server"
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles">                                
                                                    </asp:DropDownList>                       
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Referencia Produc:
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox7" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Nro. de Unidades:
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox8" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Vida Util:
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox9" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    IVA.:
                                                </td>

                                                    <td colspan="2">                       
                                                                
                                                    <asp:DropDownList ID="DropDownList5" runat="server"
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>              
                                                </td>   
                                         
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Afecta Inventario:
                                                </td>
                                                <td colspan="2">                       
                                                                
                                                    <asp:DropDownList ID="DropDownList1" runat="server"
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>              
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Cambia Descripción:
                                                </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="DropDownList2" runat="server"
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>                          
                                                </td>                       
                                            </tr>

                                            <tr>
                                                <td class="style2">
                                                    Fecha Ingreso:</td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="TextBox13" 
                                                        runat="server" 
                                                        Width="250px"                                
                                                        Font-Bold="True"                                 
                                                        CssClass="configuracionControles"></asp:TextBox>                        
                                                </td>                       
                                            </tr>


                                            </table>                    


                                    </fieldset>
                                </td>

                                <td>
                                  <table>                                   

                                    <tr>
                                        <td>
                                             <asp:ImageButton ID="ibNuevo" runat="server" Height="27px" CssClass="itemMenuSelec"
                                                  ImageUrl="~/icon/document-new.png" Width="26px" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                             <asp:ImageButton ID="ibGuarda" runat="server" Height="27px" CssClass="itemMenuSelec"
                                                  ImageUrl="~/icon/3floppy_unmount.png" Width="26px" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                             <asp:ImageButton ID="ibBorra" runat="server" Height="27px" CssClass="itemMenuSelec"
                                                  ImageUrl="~/icon/gtk-cancel.png" Width="26px" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                             <asp:ImageButton ID="ibDeshace" runat="server" Height="27px" CssClass="itemMenuSelec"
                                                  ImageUrl="~/icon/gtk-ok.png" Width="26px" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                             <asp:ImageButton ID="ibImprime" runat="server" Height="27px" CssClass="itemMenuSelec"
                                                  ImageUrl="~/icon/document-print.png" Width="26px" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                             <asp:ImageButton ID="ibBusca" runat="server" Height="27px" CssClass="itemMenuSelec"
                                                  ImageUrl="~/icon/gtk-find.png" Width="26px" onclick="ibBusca_Click" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                            <asp:TextBox id="modo" runat="server" visible="False"></asp:textbox>
                                        </td>
                                    </tr>

                                  </table>



                                </td>
            



                                </tr>
                            </table>
                        
                        </ContentTemplate>
                        

                    </asp:TabPanel>
                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="BUSQUEDA">
                        <HeaderTemplate>
                             BUSQUEDA   
                        </HeaderTemplate>

                        <ContentTemplate>

                             <table class="fondor">
                                <tr>

                                    <td>
                                        <asp:RadioButton ID="rnom" runat="server" Text="por Nombre   " Checked="True" 
                                            GroupName="ban" />
                                        <br />
                                        <asp:RadioButton ID="rced" runat="server" Text="por Cédula   " 
                                         GroupName="ban" />
                                         <br />
                                        <asp:RadioButton ID="rcod" runat="server" Text="por Código   " 
                                         GroupName="ban" />
                                    </td>
                            
                                    <td>
                                         <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>                          
                                    </td>
                            
                                    <td>
                                        <asp:Button ID="cmdBusca" runat="server" Text="Encontrar" 
                                            onclick="cmdBusca_Click" />                            
                                    </td>

                                    <td>
                                        <asp:Label ID="lblmensa" runat="server"></asp:Label>
                                    </td>
                                                   
                                </tr>                    
                            </table>


                        <table class="fondor">
                            <tr>
                                <td>
                                     <fieldset>
                                     <legend class="etiquetaCabeceraFormulario">Resultados</legend>
                                     
                                        <asp:GridView ID="GridView1" runat="server" >
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo Socio">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true" 
                                                        Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                            <asp:BoundField DataField="mcli_numero_id" HeaderText="Num. ID" />
                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                        </Columns>
                                       </asp:GridView>
                                    

                                       </fieldset>
                                </td>
                            </tr>
                        </table>
                        </ContentTemplate>

                    </asp:TabPanel>
                </asp:TabContainer>
               
            </td>
        </tr>
    </table>





</asp:Content>

