<%@ Page Title="Certificados de Depósito" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="certificadosDeposito.aspx.cs" Inherits="Default3" Culture="es-ES" UICulture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big" Text="Entrega de Certificados de Depósito"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-just-s-between">
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" CssClass="txt-small" Text="Ofi.Origen"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblOfiOrigen" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" CssClass="txt-small" Text="Suc.Origen"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblSucOrigen" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" CssClass="txt-small" Text="Sucursal Destino"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtOfiDestinoCod" runat="server" AutoPostBack="True" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucDestino" runat="server" OnSelectedIndexChanged="ddlOfiDestino_SelectedIndexChanged"
                                AutoPostBack="True" CssClass="col-7">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" CssClass="txt-small" Text="Agencia Destino"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtSucDestinoCod" runat="server" AutoPostBack="True" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlAgeDestino" runat="server"
                                OnSelectedIndexChanged="ddlSucDestino_SelectedIndexChanged"
                                AutoPostBack="True" CssClass="col-7">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" CssClass="txt-small" Text="Rango Inicial"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtRInicial" runat="server" CssClass="configuracionControles">1</asp:TextBox>
                            <asp:NumericUpDownExtender ID="txtRInicial_NumericUpDownExtender" runat="server" TargetControlID="txtRInicial" Minimum="1" Width="100" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" CssClass="txt-small" Text="Rango Final"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtRFinal" runat="server" CssClass="configuracionControles">2</asp:TextBox>
                            <asp:NumericUpDownExtender ID="txtRFinal_NumericUpDownExtender" runat="server" TargetControlID="txtRFinal" Minimum="1" Width="100" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-top: 20px">
                        <div class="caja col-3">
                            <asp:Button ID="cmdBuscar" runat="server" Text="Generar" CssClass="col-10" OnClick="cmdBuscar_Click" />
                        </div>
                        <div class="caja col-3">
                            <asp:Button ID="cmdGuardar" runat="server" Text="Guardar" OnClick="cmdGuardar_Click" CssClass="col-10" />
                        </div>
                        <div class="caja col-3">
                            <asp:Button ID="cmdImprimir" runat="server" Text="Imprimir" OnClick="cmdImprimir_Click" OnClientClick="document.getElementById('dvImprime').style.visibility = 'visible'" CssClass="col-10" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <asp:Panel ID="vegrill" runat="server" CssClass="tablaFija" Height="300px" ScrollBars="Vertical">
                        <asp:GridView ID="grdCertificados"
                            runat="server" Width="100%"
                            AutoGenerateColumns="False"
                            GridLines="None"
                            CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                            <RowStyle CssClass="fila" />

                            <Columns>
                                <asp:BoundField HeaderText="# Certificado" DataField="CERTIFICADO_NUM" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField HeaderText="Sucursal destino" DataField="SUCURSAL_DESTINO" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField HeaderText="Oficina Destino" DataField="OFICINA_DESTINO" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField HeaderText="Fecha de Ingreso" DataField="FECHA_INGRESO" ItemStyle-HorizontalAlign="Center" />
                            </Columns>

                            <AlternatingRowStyle CssClass="filaAlterna" />
                            <FooterStyle CssClass="pieTabla" />
                            <PagerStyle CssClass="paginadorTabla" />
                            <SelectedRowStyle CssClass="filaSeleccionada" />
                            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>
            <div class="col-10" style="display: none">
                <asp:Label ID="lblMensaje" runat="server" ForeColor="#FF6600"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

