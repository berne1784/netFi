
<%@ Page Language="C#" Title="Solicitud Vacaciones"  MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="AutorizaSolicitudVacaciones.aspx.cs" Inherits="Nomina_AutorizaSolicitudVacaciones"  UICulture="es" Culture="es-MX"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosRoles();
            setScrollPosOpSis();
            setScrollPosOpAsig();
        }

        function saveScrollPosRoles() {
            try {
                document.getElementById("<%=scrollPosRoles.ClientID%>").value = document.getElementById("divRoles").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRoles() {
            try {
                document.getElementById("divRoles").scrollTop =
                   document.getElementById("<%=scrollPosRoles.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //************************************************************
        function saveScrollPosOpSis() {
            try {
                document.getElementById("<%=scrollPosOpSis.ClientID%>").value = document.getElementById("divOpciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpSis() {
            try {
                document.getElementById("divOpciones").scrollTop =
                   document.getElementById("<%=scrollPosOpSis.ClientID%>").value;
            }
            catch (ex1) { };
        }


        //************************************************************
        function saveScrollPosOpAsig() {
            try {
                document.getElementById("<%=scrollPosOpAsig.ClientID%>").value = document.getElementById("divOpAsignadas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpAsig() {
            try {
                document.getElementById("divOpAsignadas").scrollTop =
                   document.getElementById("<%=scrollPosOpAsig.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosRoles" name="scrollPosRoles" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpSis" name="scrollPosOpSis" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpAsig" name="scrollPosOpAsig" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-10 txt-align-center">
                    <asp:Label ID="Label1" runat="server" Text="AUTORIZACION DE SOLICITUDES VACACIONES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">

                <!--LISTA DE SOLICITUDES PENDIENTES-->
                <div class="col-10 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label17" runat="server" Text="Solicitudes Pendientes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divOpciones" onscroll="saveScrollPosOpSis();" class="tablaFija" style="height: 345px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdSolicitudesPendientes" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Opciones..." OnRowDataBound="grdSolicitudesPendientes_RowDataBound">
                            <Columns>
                                    <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelec"
                                                runat="server" AutoPostBack="true" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                <asp:TemplateField HeaderText="COD_SOLICITUD" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblcodsolicitud" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOLICITUD") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="COD_EMPLEADO" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcodempleado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPLEADO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="SOLICITANTE" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblnombempleado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="DESCRIPCION CARGO">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldescripcargo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESC_CARGO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="FECHA INICIAL" SortExpression="dd/mm/yyyy" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblfechaini" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_INICIAL")).ToShortDateString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="FECHA FINAL" SortExpression="dd/mm/yyyy" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblfechafin" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_FINAL")).ToShortDateString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="DIAS SOLICITADOS" >
                                    <ItemTemplate>
                                        <asp:Label ID="lbldiassolicitados" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIAS_SOLICITA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="FECHA ING SOLICITUD" SortExpression="dd/mm/yyyy" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblfechaingsolicitud" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_SOLICITUD")).ToShortDateString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="REEMPLAZO">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlEmpleados"  AppendDataBoundItems="true" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Empl. Reemplazo" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoEmpleadoReemplazo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPLEADO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtObservacionesGRD" Enabled="false" Height="50px" TextMode="MultiLine" runat="server" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ESTADO DILIGENCIA">
                                    <ItemTemplate>
                                        <asp:DropDownList AutoPostBack="true" ID="cmbEstado" OnSelectedIndexChanged="cmbEstado_SelectedIndexChanged" runat="server" Width="120px" Enabled="true">
                                            <asp:ListItem Value="A">APROBADO</asp:ListItem>
                                            <asp:ListItem Value="E">NEGADO</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                        </asp:GridView>
                    </div>

                    <div class="col-10 txt-align-center">
                        <asp:Label ID="lblNumOpciones" runat="server" CssClass="txt-medium" ForeColor="#000099" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <div class="col-2 caja">
                            <asp:Button ID="cmbGuardaSoli" runat="server" CssClass="col-10" Text="GUARDAR SOLICITUD" OnClick="cmbGuardaSoli_Click"  />
                        </div>
                    </div>

                </div>

            </div>
            <div style="display: none">
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccionGrabarOp" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDesOpRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
