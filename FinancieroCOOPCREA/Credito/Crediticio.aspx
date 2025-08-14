<%@ Page Language="C#" Title="Información Crediticia" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Crediticio.aspx.cs" Inherits="Credito_Crediticio" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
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
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDatos();
        }

        function saveScrollPosDatos() {
            try {
                document.getElementById("<%=scrollPosDatos.ClientID%>").value = document.getElementById("divScrollDatos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatos() {
            try {
                document.getElementById("divScrollDatos").scrollTop = document.getElementById("<%=scrollPosDatos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>
    <input type="hidden" id="scrollPosDatos" name="scrollPosDatos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Información Crediticia" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                    <div class="col-1">
                        <asp:Label ID="Label1" runat="server" Text="CEDULA : "></asp:Label>
                    </div>
                    <div class="col-2">
                        <asp:TextBox ID="txtNumCedula" runat="server" CssClass="col-5" AutoPostBack="True" OnTextChanged="txtNumCedula_TextChanged"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtNumCedula_FilteredTextBoxExtender" FilterType="Numbers"
                            runat="server" TargetControlID="txtNumCedula">
                        </asp:FilteredTextBoxExtender>
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-4" OnClick="btnBuscar_Click" />
                    </div>
                </div>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div id="divScrollDatos" onscroll="saveScrollPosDatos();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdDatos" runat="server" CssClass="table"
                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                        <Columns>
                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGRD" runat="server" ReadOnly="true" Text='<%# Eval("FECHA_CREDITO") %>' Width="120px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nombre">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreGRD" runat="server" ReadOnly="true" Text='<%# Eval("NOMBRE") %>' Width="120px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Num. Credito">
                                <ItemTemplate>
                                    <asp:Label ID="lblSolicitud" runat="server" ReadOnly="true" Text='<%# Eval("NUMERO_CREDITO") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Solicitado">
                                <ItemTemplate>
                                    <asp:Label ID="lblSolicitado" runat="server" ReadOnly="true" Text='<%# Eval("CANT_SOLI") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Saldo Capital">
                                <ItemTemplate>
                                    <asp:Label ID="lblSalCap" runat="server" ReadOnly="true" Text='<%# Eval("SALDO_CAPITAL") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipo" runat="server" ReadOnly="true" Text='<%# Eval("PRODUCTOS") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Num. Dias Mora">
                                <ItemTemplate>
                                    <asp:Label ID="lblMoraAct" runat="server" ReadOnly="true" Text='<%# Eval("TOT_DIAS_MORA") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:Label ID="lblMora" runat="server" ReadOnly="true" Text='<%# Eval("ESTADO_CRED") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Crediticia">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstado" runat="server" ReadOnly="true" Text='<%# Eval("CREDITICIA") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CM">
                                <ItemTemplate>
                                    <asp:Label ID="txtMensa" runat="server" ReadOnly="true" Text='<%# Eval("CM") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DM">
                                <ItemTemplate>
                                    <asp:Label ID="txtMensa" runat="server" ReadOnly="true" Text='<%# Eval("DM") %>' Width="80px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
