<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupDetalleCostoJudicial.aspx.cs" Inherits="Credito_PopupDetalleCostoJudicial" UICulture="es" Culture="es-MX" %>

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

        $(document).ready(function () {
            tablaFija();
        });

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
            <div class="modal-container col-9">
                <div class="modal-header">
                    <div>
                        <h2>DETALLE DE COSTOS JUDICIALES</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <br />
                        <asp:Label ID="Label1" Font-Bold="true" ForeColor="#000066" Font-Size="15px" runat="server" Text="Número de Crédito: "></asp:Label>
                        <asp:Label ID="lblNumeroCredito" Font-Bold="true" Font-Size="15px" runat="server"></asp:Label>
                        <asp:Label ID="Label2" runat="server" Font-Bold="true" ForeColor="#000066" Style="margin-left: 20px" Font-Size="15px" Text="Socio: "></asp:Label>
                        <asp:Label ID="lblNombreSocio" Font-Bold="true" Font-Size="15px" runat="server"></asp:Label>
                        <br />
                    </div>

                    <div class="col-10 flex">
                        <div style="width: 100%; height: 300px; overflow: scroll;" class="tablaFija">
                            <asp:GridView ID="grdDetalleCostos" runat="server" Font-Size="11px" AutoGenerateColumns="False" 
                                CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="table" 
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCodigo" Text='<%# Eval("CJ_CODIGO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" Text='<%# Eval("CJ_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Costo Judicial">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblDescripcionCstJud" Text='<%# Eval("DESCRIP_COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionCstJud" Text='<%# Eval("DESCRIP_COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cod Abog.">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCodAbog" Text='<%# Eval("ABO_CODIGO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodAbog" Text='<%# Eval("ABO_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Abogado">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblAbogado" Text='<%# Eval("ABOGADO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblAbogado" Text='<%# Eval("ABOGADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fecha">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblFecha" Text='<%# Eval("CJ_FECHA") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecha" Text='<%# Eval("CJ_FECHA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CJ Num.">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblNumero" Text='<%# Eval("CJ_NUMERO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumero" Text='<%# Eval("CJ_NUMERO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cod Usu">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblCodUsuario" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodUsuario" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Usuario">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblUsuario" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUsuario" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Credito">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblNumCredito" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCredito" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Motivo">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtMotivo" Text='<%# Eval("CJ_MOTIVO") %>' runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblMotivo" Text='<%# Eval("CJ_MOTIVO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Recibo">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtRecibo" Text='<%# Eval("CJ_RECIBO") %>' runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblRecibo" Text='<%# Eval("CJ_RECIBO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Valor">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtValor" Text='<%# Eval("CJ_VALOR") %>' runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblValor" Text='<%# Eval("CJ_VALOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Estado">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblEstado" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstado" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nom Estado">
                                        <EditItemTemplate>
                                            <asp:Label ID="lblNomEstado" Text='<%# Eval("NOMBRE_ESTADO") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomEstado" Text='<%# Eval("NOMBRE_ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" Visible="false" />
                                    <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Left" Visible="False">
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                            <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit" Visible="false"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True" Visible="false" />
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                                <SelectedRowStyle BackColor="Yellow" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
