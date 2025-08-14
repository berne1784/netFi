<%@ Page Language="C#" Title="Mantenimiento Alertas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MantenimientoAlertas.aspx.cs" Inherits="LavadoActivos_MantenimientoAlertas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosAlertas();
        }

        //************************************************************************************
        function saveScrollPosAlertas() {
            try {
                document.getElementById("<%=scrollPosAlertas.ClientID%>").value = document.getElementById("divAlertas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosAlertas() {
            try {
                document.getElementById("divAlertas").scrollTop = document.getElementById("<%=scrollPosAlertas.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosAlertas" name="scrollPosAlertas" value="0" runat="server" />
    <input type="hidden" id="scrollPosBuscaAlertas" name="scrollPosBuscaAlertas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label1" runat="server" Text="MANTENIMIENTO DE ALERTAS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>

                <div class="col-10">
                    <div id="divAlertas" onscroll="saveScrollPosAlertas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 280px">
                        <asp:GridView ID="grdAlertas" CssClass="table" Width="100%" AutoGenerateColumns="false" EmptyDataText="No se ha encontrado ningun registro..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdAlertas_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="CodTipoPersona" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoTipoPersonaGRDALERTA" Text='<%# Eval("CODIGO_TIPO_PERSONA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Alerta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoAlertaGRDALERTA" Text='<%# Eval("CODIGO_ALERTA") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblDescripcionAlertaGRDALERTA" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Selecionar">
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div class="col-10 flex flex-just-center">
                    <div class="col-5 flex flex-wrap flex-align-content-center">
                        <div class="col-10 flex  flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Tipo de Persona:"></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoTipoPersona" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlTipoPersona" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoPersona_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Código Alerta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblCodigoAlerta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Alerta:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtAlerta" TextMode="MultiLine" Height="100px" CssClass="col-10" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                            </div>
                        </div>
                        <div style="display:none">
                            <asp:Label ID="lblNumRegAlerta" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
