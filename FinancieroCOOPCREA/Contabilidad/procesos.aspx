<%@ Page Title="Procesos con Comprobantes" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="procesos.aspx.cs" Inherits="Default2" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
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
            setScrollPosProcesos();
        }

        function saveScrollPosProcesos() {
            try {
                document.getElementById("<%=scrollPosProcesos.ClientID%>").value = document.getElementById("divProcesos").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosProcesos() {
            try {
                document.getElementById("divProcesos").scrollTop = document.getElementById("<%=scrollPosProcesos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosProcesos" name="scrollPosProcesos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Procesos con Comprobantes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Tipo de Busqueda" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                        <div class="col-5">
                            <asp:RadioButton ID="optNumeros" CssClass="txt-small" runat="server" AutoPostBack="True" Checked="True" GroupName="a" OnCheckedChanged="optNumeros_CheckedChanged" Text="Numero" />
                        </div>
                        <div class="col-5">
                            <asp:RadioButton ID="optFechas" CssClass="txt-small" runat="server" AutoPostBack="True" GroupName="a" OnCheckedChanged="optFechas_CheckedChanged" Text="Fechas" />
                        </div>
                    </div>

                    <div class="col-10">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-4">
                                <asp:Label ID="Label1" runat="server" Text="Moneda:"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" CssClass="col-10"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-4">
                                <asp:Label ID="Label6" runat="server" Text="Documentos:"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:DropDownList ID="cmbTipoDocBus" runat="server" CssClass="col-10"></asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <asp:Panel ID="pnlBusNumeros" runat="server">
                            <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                                <asp:Label ID="Label7" runat="server" Text="Por Número" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label4" runat="server" Text="Número Inicio:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtNumI" CssClass="col-10" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label5" runat="server" Text="Número Final:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtNumF" CssClass="col-10" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <asp:Panel ID="pnlBusFechas" runat="server">
                            <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                                <asp:Label ID="Label10" runat="server" Text="Por Fechas" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label8" runat="server" Text="Fecha Inicio:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtFechaInicio" CssClass="col-8" runat="server"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" TargetControlID="txtFechaInicio">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-4">
                                    <asp:Label ID="Label9" runat="server" Text="Fecha Final:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtFechaFinal" CssClass="col-8" runat="server"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image4" TargetControlID="txtFechaFinal">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </div>
                            </div>
                        </asp:Panel>
                    </div>

                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Text="Buscar" CssClass="col-10 caja" />
                    </div>

                    <div class="col-10">
                        <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                            <asp:Label ID="Label11" runat="server" Text="Estados" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                        <asp:RadioButtonList ID="optTipos" runat="server" RepeatDirection="Vertical" CssClass="txt-small">
                            <asp:ListItem Selected="True" Value="M">Mayorizar</asp:ListItem>
                            <asp:ListItem Value="P">Pendiente</asp:ListItem>
                            <asp:ListItem Value="A">Anular</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdProcesar" runat="server" Text="Procesar" OnClick="cmdProcesar_Click" CssClass="col-10" />
                    </div>

                    <div class="col-10">
                        <div class="col-10 flex">
                            <asp:Label ID="lblNumSiFallos" runat="server" ForeColor="#000066"></asp:Label>
                        </div>
                        <div class="col-10 flex">
                            <asp:Label ID="lblNumFallos" runat="server" ForeColor="#000066"></asp:Label>
                        </div>
                    </div>
                    <div class="col-10">
                        <div class="col-10 flex">
                            <asp:Label ID="lblMensaje" runat="server" ForeColor="#000066"></asp:Label>
                        </div>
                    </div>
                </div>
                <div class="col-8 caja">
                    <div id="divProcesos" onscroll="saveScrollPosProcesos();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                        <asp:GridView ID="grdComprobantes" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            runat="server" AutoGenerateColumns="False" Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="Documento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDocumento" runat="server" Text='<%# Eval("documento") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("com_numero") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fecha">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecha" runat="server" Text='<%# Eval("com_fecha") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblConcepto" runat="server" Text='<%# Eval("com_concepto") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fuente">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFuente" runat="server" Text='<%# Eval("com_fuente") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstado" runat="server" Text='<%# Eval("com_estado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="D">
                                    <ItemTemplate>
                                        <asp:Label ID="lblD" runat="server" Text='<%# Eval("d") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="C">
                                    <ItemTemplate>
                                        <asp:Label ID="lblC" runat="server" Text='<%# Eval("c") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Seleccionar">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSeleccionar" Checked='<%# DataBinder.Eval(Container.DataItem, "selecionado").Equals("1") ? true : false %>' runat="server" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mensaje">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMensaje" runat="server" Text='<%# Eval("mensaje") %>'></asp:Label>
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

