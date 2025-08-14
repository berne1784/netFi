<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupPolizasRenovadas.aspx.cs" Inherits="Caja_PopupPolizasRenovadas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function cancel() {
            window.parent.document.getElementById('btnCancelEx').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>PÓLIZAS RENOVADAS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-1">
                            <asp:Label ID="Label1" runat="server" Text="Póliza" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-1">
                            <asp:Label ID="lblNumeroPoliza" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Label"></asp:Label>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label2" runat="server" Text="Socio:" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-7">
                            <asp:Label ID="lblCodigoSocio" runat="server" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                            <asp:Label ID="lblNombreSocio" runat="server" Font-Bold="true" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                        </div>
                        
                    </div>
                    <div style="width: 100%; height: 300px; overflow: scroll; margin-top:10px">
                        <asp:GridView ID="grdPolizasRenovadas" runat="server" AutoGenerateColumns="False" Width="100%" EmptyDataText="No se ha encontrado ningun registro..." 
                            CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="Nro.Poliza">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroPlazoGRDPOLIRENO" runat="server" Text='<%# Eval("codigo_plazo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro.Póliza Reno.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroPolizaRenovadaGRDPOLIRENO" runat="server" Text='<%# Eval("poliza_renovada") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Capital">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCapitalPolizaRenovadaGRDPOLIRENO" runat="server" Text='<%# Eval("CAPITAL_POLIZA_RENOVA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Renovación" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoRenovacionGRDPOLIRENO" runat="server" Text='<%# Eval("TIPO_RENOVACION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
