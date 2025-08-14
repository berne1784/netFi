<%@ Page Language="C#" Title="Baja de Bienes" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="BajaBienes.aspx.cs" Inherits="ActivosFijos_BajaBienes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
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
            setScrollPosBajaBienes();
            setScrollPosBienes();
        }
        //*******************************
        function saveScrollPosBajaBienes() {
            try {
                document.getElementById("<%=scrollPosBajaBienes.ClientID%>").value = document.getElementById("divBajaBienes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBajaBienes() {
            try {
                document.getElementById("divBajaBienes").scrollTop = document.getElementById("<%=scrollPosBajaBienes.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienes() {
            try {
                document.getElementById("<%=scrollPosBienes.ClientID%>").value = document.getElementById("divBienes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienes() {
            try {
                document.getElementById("divBienes").scrollTop = document.getElementById("<%=scrollPosBienes.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************
    </script>
    <input type="hidden" id="scrollPosBajaBienes" name="scrollPosBajaBienes" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienes" name="scrollPosBienes" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Proceso de Baja de Bienes" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-10 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label7" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label2" runat="server" Text="# Documento: "></asp:Label>
                            <br />
                            <asp:Label ID="lblNumDocumento" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            <asp:TextBox ID="txtNumDocBusqueda" runat="server" AutoPostBack="true" Style="display: none"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label3" runat="server" Text="Fecha: "></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFecha" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Usuario: "></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodUsuario" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlUsuarios" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Observaciones: "></asp:Label>
                            <br />
                            <asp:TextBox ID="txtObservaciones" runat="server" Height="60px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>

                        <div class="col-1 caja" style="display: none">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                            <input id="Hiddeni" type="hidden" />
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnImprimirPDF" runat="server" Text="Imp. PDF" OnClick="btnImprimirPDF_Click" CssClass="col-10" />
                        </div>
                    </div>


                    <div style="display: none">
                        <asp:Label ID="Label5" runat="server" Text="Sucursal: " Visible="false"></asp:Label>
                        <asp:TextBox ID="txtCodSucursal" runat="server" Width="40px" Enabled="False" Visible="false"></asp:TextBox>
                        <asp:DropDownList ID="ddlSucursales" runat="server" Width="160px" Visible="false" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-10 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label8" runat="server" Text="Listado de Bienes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center">
                        <asp:RadioButtonList ID="rblActivosBienesControl" CssClass="txt-medium col-5" Font-Bold="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblActivosBienesControl_SelectedIndexChanged" AutoPostBack="true" runat="server">
                            <asp:ListItem Selected="True" Value="A"><b>Activos</b></asp:ListItem>
                            <asp:ListItem Value="B"><b>Bienes de Control</b></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div id="divBajaBienes" onscroll="saveScrollPosBajaBienes();" class="tablaFija" style="height: 450px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdBajaBienes" runat="server" CssClass="table" OnRowDataBound="grdBajaBienes_RowDataBound"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroFilaGRD" Text='<%# Container.DataItemIndex + 1%>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBienDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBienCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Motivo">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlMotivoGRD" runat="server"></asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Serie">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSerieGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_SERIE")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBienValorGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ID Doc.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBienIdDocgrdGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CI_DOCUMENTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Motivo" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMotivoBienGRD" runat="server" Enabled="false"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                        <asp:Label ID="Label9" runat="server" Text="Bienes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divBienes" onscroll="saveScrollPosBienes();" class="tablaFija" style="height: 170px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdBienes" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="# Doc.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDocGRDBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BB_DOCUMENTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumDocGRDBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripcion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripGRDBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorGRDBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_VALOR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="SERIE">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSerieGRDUSBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_SERIE")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
