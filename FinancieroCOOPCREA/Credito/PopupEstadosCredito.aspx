<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupEstadosCredito.aspx.cs" Inherits="Credito_PopupEstadosCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelEx').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
            }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-6">
                <div class="modal-header">
                    <div>
                        <h2>ESTADOS DEL CRÉDITO</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <br />
                        <asp:Label ID="Label1" Font-Bold="true" Font-Size="15px" runat="server" Text="Número de Crédito: "></asp:Label>
                        <asp:Label ID="lblNumeroCredito" Font-Bold="true" Font-Size="15px" runat="server" ForeColor="#000066"></asp:Label>
                        <asp:Label ID="Label2" runat="server" Font-Bold="true" Style="margin-left: 20px" Font-Size="15px" Text="Socio: "></asp:Label>
                        <asp:Label ID="lblNombreSocio" Font-Bold="true" Font-Size="15px" runat="server" ForeColor="#000066"></asp:Label>
                        <br />
                    </div>

                    <div class="col-10 flex">
                        <div id="divScroll" onscroll="saveScrollPos();" style="height: 300px; width: 100%; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdEstadosCredito" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun estado del Cródito...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Número Crédito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroCreditoGRDESTCRED" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioGRDESTCRED" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreUsuarioGRDESTCRED" Text='<%# Eval("USUARIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDESTCRED" Text='<%# Eval("FECHA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoCredGRDESTCRED" Text='<%# Eval("ESTADO_CRED") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Descrip.Est.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionEstadoGRDESTCRED" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label3" runat="server" Text="Total Días Tramite: " Font-Bold="true" CssClass="txt-big"></asp:Label>
                        <asp:Label ID="lblTotalDiasTramite" runat="server" Text="0" Font-Bold="true" CssClass="txt-big" ForeColor="#000066"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
