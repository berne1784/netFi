<%@ Page Title="Diario General" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="diariogeneral.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Diario General" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10" style="display: none">
                        <asp:Label ID="Label3" runat="server" Text="Moneda" CssClass="col-10"></asp:Label>
                        <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" OnTextChanged="txtMoneda_TextChanged" CssClass="col-2"></asp:TextBox>
                        <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" CssClass="col-7">
                        </asp:DropDownList>
                        <asp:Label ID="lblMensajeMoneda" runat="server"></asp:Label>
                    </div>

                    <div class="col-10">
                        <asp:Label ID="Label4" runat="server" Text="Doc Inicial" CssClass="col-10"></asp:Label>
                        <asp:TextBox ID="txtTipoDocI" runat="server" AutoPostBack="True" OnTextChanged="txtTipoDocI_TextChanged" CssClass="col-2"></asp:TextBox>
                        <asp:DropDownList ID="cmbTipoDocI" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDocI_SelectedIndexChanged" CssClass="col-7">
                        </asp:DropDownList>
                        <asp:Label ID="lblMensajeTipoDocI" runat="server"></asp:Label>
                    </div>

                    <div class="col-10">
                        <asp:Label ID="Label5" runat="server" Text="Doc Final" CssClass="col-10"></asp:Label>
                        <asp:TextBox ID="txtTipoDocF" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTipoDocF_TextChanged"></asp:TextBox>
                        <asp:DropDownList ID="cmbTipoDocF" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDocF_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:Label ID="lblMensajeTipoDocF" runat="server"></asp:Label>
                    </div>

                    <div class="col-10">
                        <asp:Label ID="Label6" runat="server" Text="Fecha Inicial" CssClass="col-10"></asp:Label>
                        <asp:TextBox ID="txtFechaI" runat="server" CssClass="col-5"></asp:TextBox>
                        <asp:CalendarExtender
                            ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                            PopupButtonID="Image3" TargetControlID="txtFechaI">
                        </asp:CalendarExtender>
                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                    </div>

                    <div class="col-10">
                        <asp:Label ID="Label7" runat="server" Text="Fecha Final" CssClass="col-10"></asp:Label>
                        <asp:TextBox ID="txtFechaF" runat="server" CssClass="col-5"></asp:TextBox>
                        <asp:CalendarExtender ID="txtFechaF_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy"
                            PopupButtonID="Image4" TargetControlID="txtFechaF">
                        </asp:CalendarExtender>
                        <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                    </div>

                    <div class="col-10" style="margin-top: 10px">
                        <asp:Label ID="Label8" runat="server" Text="Estados" ForeColor="#000066" CssClass="col-10 txt-medium txt-align-center" Font-Bold="true" Style="border-bottom: 1px solid #c2c2c2"></asp:Label>
                        <asp:RadioButtonList ID="optTipos" runat="server" RepeatDirection="Vertical" CssClass="txt-small">
                            <asp:ListItem Selected="True" Value="M">Mayorizar</asp:ListItem>
                            <asp:ListItem Value="P">Pendiente</asp:ListItem>
                            <asp:ListItem Value="A">Anular</asp:ListItem>
                            <asp:ListItem Value="T">Todos</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdVerPantalla" runat="server" OnClick="cmdVerPantalla_Click" CssClass="col-10" Text="Ver Pantalla" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdExcel" runat="server" CssClass="col-10" Text="Excel" OnClick="cmdExcel_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdPDF" runat="server" CssClass="col-10" Text="PDF" OnClick="cmdPDF_Click" />
                    </div>
                </div>
                <div class="col-8 caja">
                    <asp:Panel ID="pnlVer" runat="server">
                        <div class="col-10">
                            <div style="width: 100%; height: 445px; overflow: scroll;">
                                <asp:DataList ID="dtLstDiarioGeneral" runat="server" DataKeyField="COM_NUMERO" OnItemDataBound="dtLstDiarioGeneral_ItemDataBound" Width="100%">
                                    <ItemTemplate>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-s-between" style="margin-top: 20px">
                                            <div class="col-1">
                                                <asp:Label ID="Label9" runat="server" Text="Fecha:" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="lblFecha" ForeColor="#000066" Font-Bold="true" runat="server" Text='<%# Convert.ToDateTime(Eval("COM_FECHA")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label10" runat="server" Text="Comprobante:" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="lblComprobante" ForeColor="#000066" Font-Bold="true" runat="server" Text='<%# Bind("COM_NUMERO") %>'></asp:Label>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label11" runat="server" Text="Estado:" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" Text='<%# Bind("COM_ESTADO") %>'></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10">
                                            <asp:GridView ID="grdDetalle" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                AutoGenerateColumns="False" OnRowDataBound="grdDetalle_RowDataBound" ShowFooter="True" Width="100%">
                                                <Columns>
                                                    <asp:BoundField DataField="CUE_CODIGO" HeaderText="Código">
                                                        <HeaderStyle Width="100px" />
                                                        <ItemStyle Width="100px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CUE_DESCRIPCION" HeaderText="Descripción" />
                                                    <asp:TemplateField HeaderText="Concepto">
                                                        <FooterTemplate>
                                                            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Medium" Text="TOTAL-------&gt;"></asp:Label>
                                                        </FooterTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblConcepto" runat="server" Text='<%# Bind("COM_CONCEPTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Débito">
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTotalDebito" runat="server" Font-Bold="True" Font-Size="Small"></asp:Label>
                                                        </FooterTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDebito" runat="server" Text='<%# Bind("DEBITO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterStyle HorizontalAlign="Right" Width="100px" />
                                                        <HeaderStyle Width="100px" />
                                                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Crédito">
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTotalCredito" runat="server" Font-Bold="True" Font-Size="Small"></asp:Label>
                                                        </FooterTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCredito" runat="server" Text='<%# Bind("CREDITO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterStyle HorizontalAlign="Right" Width="100px" />
                                                        <HeaderStyle Width="100px" />
                                                        <ItemStyle HorizontalAlign="Right" Width="100px" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </ItemTemplate>
                                </asp:DataList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-end" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label12" runat="server" Text="TOTAL GENERAL ----------------->" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="lblTotalGD" runat="server" CssClass="txt-medium col-10 txt-align-right" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="lblTotalGC" runat="server" CssClass="txt-medium col-10 txt-align-right" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlImprimir" runat="server">
                        <div class="col-10 flex flex-just-center">
                            <iframe id="IframeImprimir" runat="server" class="col-10" style="height: 450px;"></iframe>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdPDF"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

