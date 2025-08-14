<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="BusquedaSociosHipotecas.aspx.cs" Inherits="Credito_BusquedaSociosHipotecas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mecodigo, me, codigo, texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBoxPopup1" runat="server" />
            <div class="modal-container col-5">
                <div class="modal-header">
                    <div>
                        <div>
                            <h2>BUSQUEDA DE SOCIOS </h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:RadioButton ID="rnom" runat="server" Text="por Nombre   " CssClass="txt-small" Checked="True" GroupName="ban" />
                            <br />
                            <asp:RadioButton ID="rced" runat="server" Text="por Cédula   " CssClass="txt-small" GroupName="ban" />
                            <br />
                            <asp:RadioButton ID="rcod" runat="server" Text="por Código   " CssClass="txt-small" GroupName="ban" />
                        </div>

                        <div class="col-2">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="Buscar" CssClass="col-10 bg-high-blue" />
                        </div>
                    </div>

                    <asp:Panel ID="Panel1" CssClass="tablaFija" runat="server" Height="300px" ScrollBars="Vertical">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            OnRowCommand="GridView1_RowCommand" Width="100%" EmptyDataText="No existe ningun socio con el nombre ingresado..." OnRowCreated="GridView1_RowCreated">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigo" runat="server"
                                            Text='<%# Eval("codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombres" runat="server"
                                            Text='<%# Eval("nombres") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="mcli_numero_id" HeaderText="Num. ID" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
