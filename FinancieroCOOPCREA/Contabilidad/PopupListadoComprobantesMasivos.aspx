<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupListadoComprobantesMasivos.aspx.cs" Inherits="Contabilidad_PopupListadoComprobantesMasivos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('Hidden2').value = codigo;
            window.parent.document.getElementById('btnOkay1').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel1').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Listado de Comprobantes</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <div style="width: 100%; height: 300px; overflow: scroll;">
                                    <asp:GridView ID="grdComprobantes" CssClass="table col-10" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdComprobantes_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod.Suc.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSucursalGRD" runat="server" Text='<%# Eval("codigo_sucursal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Documento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDocumentosGRD" runat="server" Text='<%# Eval("documento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("com_numero") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRD" runat="server" Text='<%# Eval("com_fecha") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# Eval("com_estado") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificador">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdentificadorGRD" runat="server" Text='<%# Eval("identificador") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-Width="100px" />
                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%;">
                                    <tr>
                                        <td style="text-align: center;" class="auto-style1">
                                            <asp:RadioButton ID="optNumeros" runat="server" Checked="True" GroupName="a" Text="Numero" AutoPostBack="True" OnCheckedChanged="optNumeros_CheckedChanged" />
                                        </td>
                                        <td style="text-align: center;" class="auto-style1">
                                            <asp:RadioButton ID="optFechas" runat="server" GroupName="a" Text="Fechas" AutoPostBack="True" OnCheckedChanged="optFechas_CheckedChanged" />
                                        </td>
                                        <td rowspan="2">
                                            <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="width: 90%;">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label1" runat="server" Text="Documentos"></asp:Label>
                                                        <br />
                                                        <asp:DropDownList ID="cmbTipoDocBus" runat="server" Width="200px">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="width: 40%">
                                                        <asp:Panel ID="pnlBusFechas" runat="server">
                                                            <table style="width: 100%;">
                                                                <tr>
                                                                    <td style="width: 150px">Fecha Inicio</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFechaInicio" runat="server"></asp:TextBox>
                                                                        <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" TargetControlID="txtFechaInicio">
                                                                        </asp:CalendarExtender>
                                                                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 150px">Fecha Final</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFechaFinal" runat="server"></asp:TextBox>
                                                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image4" TargetControlID="txtFechaFinal">
                                                                        </asp:CalendarExtender>
                                                                        <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlBusNumeros" runat="server">
                                                            <table style="width: 100%;">
                                                                <tr>
                                                                    <td style="width: 150px">Numero Inicio</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNumI" runat="server"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 150px">Numero Final</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNumF" runat="server"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                    <td>
                                                        <asp:RadioButtonList ID="optEstados" runat="server" Style="font-weight: 700; font-size: small;" RepeatColumns="2">
                                                            <asp:ListItem Selected="True">TODOS</asp:ListItem>
                                                            <asp:ListItem Value="P">Pendientes</asp:ListItem>
                                                            <asp:ListItem Value="M">Mayorizados</asp:ListItem>
                                                            <asp:ListItem Value="I">Incompletos</asp:ListItem>
                                                            <asp:ListItem Value="A">Anulados</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label38" runat="server" Text="Sucursal" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtCodigoSucursalDestino" CssClass="col-1" runat="server" Font-Bold="true"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlSucursalDestino" CssClass="col-5" runat="server" Font-Bold="true" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalDestino_SelectedIndexChanged"></asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
