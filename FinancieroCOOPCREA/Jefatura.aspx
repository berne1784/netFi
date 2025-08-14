<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Jefatura.aspx.cs" Inherits="Jefatura" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .auto-style42 {
            width: 490px;
        }
        .auto-style44 {
            width: 571px;
        }
        .auto-style46 {
            width: 70px;
        }
        .auto-style52 {
            width: 460px;
        }
        .auto-style53 {
            width: 88px;
        }
    </style>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <table class="tablaCertificadosDeposito">
            <tr>
                <td class="auto-style42">

                    <div class="mensajes">
                        <asp:Label ID="lblMensaje" runat="server" ForeColor="#FF6600"></asp:Label>
                    </div>

                    <h1 class="etiquetaCabeceraTabla">JEFATURA</h1>
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                   
                   
                    <uc1:okmessagebox id="OKMessageBox1" runat="server" />
                </td>
            </tr>
        </table>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <table class="anchoTotal">
        <tr><td class="auto-style53"></td></tr>
        <tr>
            <td class="auto-style53">
                BUSQUEDA :</td>
            <td class="auto-style46">
                <asp:TextBox ID="TextBox2" runat="server" Width="335px"></asp:TextBox>
            </td>
            <td class="auto-style44">
                <asp:Button ID="Button1" runat="server" Text="BUSCAR" />
            </td>
        </tr>

    </table>
    <table class="anchoTotal">
        <tr>
            <td>
            </td>
            <td></td>
        </tr>
               
        <tr>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td class="auto-style52" align="center">
                <asp:Label ID="Label1" runat="server" Text="DEATALLE DE LOS CLIENTES" CssClass="etiquetaCabeceraTabla"></asp:Label>

                
                <asp:GridView ID="gvClientes" runat="server" AutoGenerateColumns="False" CssClass="ui-menu" GridLines="None" Height="149px"  style="margin-top: 0px" Width="524px">
                                 <RowStyle BackColor="#CCCCCC" CssClass="fila" ForeColor="#333333" />
                                 <AlternatingRowStyle BackColor="White" CssClass="filaAlterna" ForeColor="#284775" />
                                 <Columns>
                                     <asp:TemplateField HeaderText="Mensaje" Visible="False">
                                         <ItemTemplate>
                                             <asp:TextBox ID="txtMensa" runat="server" ReadOnly="true" Text='<%# Eval("mensaje") %>' Width="80px"></asp:TextBox>
                                         </ItemTemplate>
                                     </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Fecha Vigencia" Visible="False">
                                         <ItemTemplate>
                                             <asp:TextBox ID="txtFechaVigencia" runat="server" ReadOnly="true" Text='<%# Eval("fecha_vigencia") %>' Width="80px"></asp:TextBox>
                                         </ItemTemplate>
                                     </asp:TemplateField>
                                     <asp:BoundField DataField="codigo_mensaje" HeaderText="CODIGO" ItemStyle-HorizontalAlign="Center">
                                     <ItemStyle HorizontalAlign="Center" />
                                     </asp:BoundField>
                                     <asp:BoundField DataField="mensaje" HeaderText="NOMBRE" ItemStyle-HorizontalAlign="Center">
                                     <ItemStyle HorizontalAlign="Center" />
                                     </asp:BoundField>
                                     <asp:BoundField DataField="fecha_vigencia" HeaderText="FECHA" ItemStyle-HorizontalAlign="Center">
                                     <ItemStyle HorizontalAlign="Center" />
                                     </asp:BoundField>
                                     <asp:CommandField HeaderText="Selecionar" ShowSelectButton="True"/>
                                 </Columns>
                                 <EditRowStyle BackColor="#9966FF" />
                                 <FooterStyle BackColor="#5D7B9D" CssClass="pieTabla" ForeColor="White" />
                                 <HeaderStyle BackColor="#669999" CssClass="cabeceraTabla" />
                                 <%--<PagerSettings FirstPageImageUrl="~/imagenes/control_start_blue.png" LastPageImageUrl="~/imagenes/control_end_blue.png" Mode="NextPreviousFirstLast" NextPageImageUrl="~/imagenes/control_fastforward_blue.png" PageButtonCount="20" PreviousPageImageUrl="~/imagenes/control_rewind_blue.png" />--%>
                                 <PagerStyle CssClass="paginadorTabla" />
                                 <SelectedRowStyle BackColor="#FFFF66" CssClass="filaSeleccionada" />
                                 <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                 <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                 <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                 <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                             </asp:GridView>




            </td>
            <td valign="top">
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="NOMBRE : "></asp:Label>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <asp:Label ID="Label3" runat="server" Text="FECHA : "></asp:Label>

                        </td>
                        <td>
                            <asp:TextBox ID="txtFecha" 
                            runat="server"
                            CssClass="configuracionControles"                            
                            AutoPostBack="True" Width="64px"></asp:TextBox>
            
                         <asp:MaskedEditExtender ID="txtFecha_MaskedEditExtender"
                                        Mask="99/99/9999"
                                        MaskType="Date"
                                        runat="server" TargetControlID="txtFecha">
                                    </asp:MaskedEditExtender>
            
                          <asp:CalendarExtender ID="txtFecha_CalendarExtender" 
                                runat="server"
                                Enabled="true"
                                Format="dd/MM/yyyy"
                                PopupButtonID="Image5"
                                TargetControlID="txtFecha"></asp:CalendarExtender>
                                   
                                    
                        <asp:Image ID="Image5" runat="server" 
                            ImageUrl="~/Images/Calendar_scheduleHS.png" style="width: 16px" />
                        </td>
                    </tr>

                    <tr>
                        <td>

                            &nbsp;</td>
                        <td>
                            <table>
                                <tr>
                                    <td>
                                         <asp:Button ID="Button3" runat="server" Text="NUEVO" />
                                    </td>
                                    <td>
                                         <asp:Button ID="Button2" runat="server" Text="GUARDAR" style="margin-left: 28px" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>

            </td>
        </tr>
               
    </table>
</ContentTemplate>
    </asp:UpdatePanel>
    
</asp:Content>
