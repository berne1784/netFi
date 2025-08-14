<%@ Page Language="C#" Title="Bandeja de Contratos del Lider" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaLider.aspx.cs" Inherits="AdministracionContratosProv_BandejaLider" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosContratosPend();
        }

        function saveScrollPosContratosPend() {
            try {
                document.getElementById("<%=scrollPosContratosPend.ClientID%>").value = document.getElementById("divScrollContratosPend").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContratosPend() {
            try {
                document.getElementById("divScrollContratosPend").scrollTop = document.getElementById("<%=scrollPosContratosPend.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosContratosPend" name="scrollPosContratosPend" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Contratos del Lider" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div id="divScrollContratosPend" onscroll="saveScrollPosContratosPend();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdContratosLider" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe contratos..." OnRowDataBound="grdContratosLider_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelec" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelec_CheckedChanged" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estados">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlEstadosGRDCONLIDER" Enabled="false" AppendDataBoundItems="true" runat="server">
                                        <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                        <asp:ListItem Value="M">Mantenimiento</asp:ListItem>
                                        <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Obs">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservacionesGRDCONLIDER" Enabled="false" runat="server" TextMode="MultiLine" Height="50px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Contrato">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoContratoSecuenciaGRDCONLIDER" Text='<%# Eval("CODIGO_CONTRATO_SECUENCIA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Solicitante">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSolicitanteGRDCONLIDER" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreSolicitanteGRDCONLIDER" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Proveedor">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoProveedorSecGRDCONLIDER" Text='<%# Eval("PROV_CODIGO") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreProveedorSecGRDCONLIDER" Text='<%# Eval("PROVEEDOR") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Ingreso">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaIngresoGRDCONLIDER" Text='<%# Convert.ToDateTime(Eval("FECHA_INGRESO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizar_Click" />
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblNUMRegContratosPend" runat="server" Text="0"></asp:Label>
                <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                <input id="sNumeroRegistro" type="hidden" />
                <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
