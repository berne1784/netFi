<%@ Page Language="C#" Title="Cupo de Crédito para Vinculados" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CupoCreditoUsuariosVinculados.aspx.cs" Inherits="Riesgos_CupoCreditoUsuariosVinculados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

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

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCajaChica();
        }

        //************************************************************************************
        function saveScrollPosCajaChica() {
            try {
                document.getElementById("<%=scrollPosCajaChica.ClientID%>").value = document.getElementById("divCajaChica").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCajaChica() {
            try {
                document.getElementById("divCajaChica").scrollTop = document.getElementById("<%=scrollPosCajaChica.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************
    </script>
    <input type="hidden" id="scrollPosCajaChica" name="scrollPosCajaChica" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Cupo de Crédito para Vinculados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex flex-just-center">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo Cupo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTipoCupo" CssClass="col-2" runat="server">
                                <asp:ListItem Selected="True" Value="-1">--Seleccionar--</asp:ListItem>
                                <asp:ListItem Value="1000">Cupo Global</asp:ListItem>
                                <asp:ListItem Value="2000">Cupo Individual</asp:ListItem>
                                <asp:ListItem Value="3000">Patrimonio Constituido</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Cupo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCupo" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>

                    <div id="divCajaChica" onscroll="saveScrollPosCajaChica();" class="col-10 tablaFija" style="overflow-y: scroll; height: 100px">
                        <asp:GridView ID="grdCuposUsuarios" Width="100%" CssClass="table" AutoGenerateColumns="false"
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdCuposUsuarios_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoUsuarioGRDCUPUSU" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Cupo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionTipoCupoGRDCUPUSU" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_CUPO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="VALOR">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorGRDCUPUSU" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaGRDCUPUSU" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="eliminar" ControlStyle-ForeColor="#990000" Text="Eliminar" ItemStyle-Width="100px"></asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
