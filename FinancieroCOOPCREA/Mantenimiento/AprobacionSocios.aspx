<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="AprobacionSocios.aspx.cs" Inherits="Mantenimiento_AprobacionSocios" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <table width="100%">
                <tr>
                    <td align="center">

                        <asp:Label ID="Label1" runat="server" CssClass="etiquetaCabeceraFormulario" Text="APROBACIÓN DE INGRESO DE SOCIOS"></asp:Label>

                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td align="center">
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label2" runat="server" Text="Fecha Inicial: "></asp:Label>

                                </td>
                                <td>                                    
                                    <asp:TextBox ID="txtFechaI" runat="server" CssClass="configuracionControles" Width="70px"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11" TargetControlID="txtFechaI">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                                <td valign="top">
                                    <asp:Label ID="Label6" runat="server" Text="Estado Socios"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtCodEstSocios" runat="server" Enabled="False" Width="20px"></asp:TextBox>
                                    <asp:DropDownList ID="ddlEstadoSocios" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEstadoSocios_SelectedIndexChanged">
                                        <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                    </asp:DropDownList>

                                </td>
                                <td>
                                    <br />
                                    <asp:Button ID="btnConsultar" runat="server" CssClass="botonesFormularios" OnClick="btnConsultar_Click" Text="Consultar" />

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label3" runat="server" Text="Fecha Final: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtFechaFinal" runat="server" Width="70px"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaFinal">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />

                                </td> 
                                                             
                            </tr>
                        </table>
                    </td>
                                      
                    <td align="center">
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label4" runat="server" Text="Fecha de Aprobación: "></asp:Label>

                                </td>
                                <td>                                    
                                    <asp:TextBox ID="txtFechaAprobacion" runat="server" Width="70px"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaAprobacion_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy" PopupButtonID="Imag2" TargetControlID="txtFechaAprobacion">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Imag2" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                                <td>

                                    <asp:Button ID="btnGuardar" runat="server" CssClass="botonesFormularios" OnClick="btnGuardar_Click" Text="Guardar" />

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label5" runat="server" Text="Número de Acta: "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtNumActa" runat="server" Width="70px"></asp:TextBox>                                     

                                </td>
                                <td>

                                    <asp:Button ID="btnEliminar" runat="server" CssClass="botonesFormularios" OnClick="btnEliminar_Click" Text="Eliminar" />

                                </td>
                                <td>

                                    <asp:Label ID="lblOpcion" runat="server" Visible="False"></asp:Label>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>               
              
            </table>            

            <table width="100%">
                <tr>
                    <td>
                        <asp:Panel ID="Panel1" runat="server" Width="1111px" Height="200px" ScrollBars="Vertical">
                            <asp:GridView ID="grdListaSocios" runat="server" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="No hay Datos...">
                                <Columns>
                                     <asp:TemplateField HeaderText="Cod. Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSucursalGRDLISTSOCIOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSocioGRDLISTSOCIOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nom. Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomSocioGRDLISTSOCIOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Fecha Ingreso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechIngresoGRDLISTSOCIOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_INGRESO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Aprobación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaAprobGRDLISTSOCIOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_APROBACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Acta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumActaGRDLISTSOCIOS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_ACTA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                    
                                    <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged"/>  <%----%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>