<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AprobarLiquidacionCta.aspx.cs" Inherits="AprobarLiquidacionCta" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">


    <%-- <script language="javascript" type="text/javascript">

    function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdNotificaciones.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].select) {
                        items[i].select = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'white'

                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
        }
    </script>--%>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table style="width: 100%;">
                <tr>
                    <td>
                        <asp:Button ID="cmdGrabar" runat="server" Text="Grabar" CssClass="botonesFormularios" Height="30px" Width="90px" OnClick="cmdGrabar_Click" />
                    </td>
                </tr>
            </table>
            <div class="txt-align-right">
            <asp:CheckBox ID="chkLiqCtaAnulada" CssClass="col-10 flex flex-align-items-center txt-medium" style="margin-bottom: 8px;" runat="server" AutoPostBack="True" Text="     Anulados" OnCheckedChanged="chkLiqCtaAnulada_CheckedChanged" />
            </div>
            <div style="width: 100%; max-height: 450px; min-height: 200px; overflow: auto; margin-top: 20px;">
                <asp:GridView ID="grdSolicitudes" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="col-10 table" EmptyDataText="no hay registros ....">
                    <Columns>
                        <asp:TemplateField HeaderText="# Soli">
                            <ItemTemplate>
                                <asp:Label ID="lblCodLiquidacion" Text='<%# Eval("CODIGO_SOL_LIQUIDACION") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FECHA_SOLICITUD" HeaderText="Fecha" />

                        <asp:TemplateField HeaderText="Sucursal">
                            <ItemTemplate>
                                <asp:Label ID="lblSucursal" Text='<%# Eval("SUCURSAL") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Cod.Socio">
                            <ItemTemplate>
                                <asp:Label ID="lblCodSocio" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="NOMBRES_SOCIO" HeaderText="Socio" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <asp:Label ID="lblestados" Text='<%# Eval("ESTADO") %>' runat="server" Style="display: none"></asp:Label>
                                <asp:DropDownList ID="cmdEstado" AutoPostBack="true" OnSelectedIndexChanged="cmdEstado_SelectedIndexChanged" runat="server" Width="150px">
                                    <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                    <asp:ListItem Value="A">Autorizada</asp:ListItem>                                                
                                    <asp:ListItem Value="E">Anulado</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Motivo Salida">
                            <ItemTemplate>
                                <asp:TextBox ID="txtMotivoSalida" Text='<%# Eval("MOTIVO_SALIDA") %>' runat="server" Width="300px"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Observaciones">
                            <ItemTemplate>
                                <asp:TextBox ID="txtObservaciones" Text='<%# Eval("OBSERVACION") %>' runat="server" Width="300px"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Codigo Certificado" Visible="false">
                            <ItemTemplate>
                                <asp:TextBox ID="txtCodPlazoFijo" Text='<%# Eval("COD_CERTIFICADO") %>' runat="server" Width="100px" Style="display: none"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Certificados">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTotInversion" Text='<%# Eval("TOT_CERTIFICADOS") %>' runat="server" Width="100px"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="table-header bg-high-blue color-white" />
                </asp:GridView>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
