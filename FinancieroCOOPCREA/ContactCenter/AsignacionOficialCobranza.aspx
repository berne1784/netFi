<%@ Page Title="Asignación Oficial Conbranza" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AsignacionOficialCobranza.aspx.cs" Inherits="Incorporar_AsignacionOficialCobranza" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                document.getElementById('<%=lblMenGra.ClientID%>').value = null;
                spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            else { spanChk.parentElement.parentElement.style.backgroundColor = 'white'; }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdDatos.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'white'

                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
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
        //*******************************************

    </script>
    <input type="hidden" id="scrollPosDatos" name="scrollPosDatos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="500px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        Asignación Oficial de Cobranza
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-center">
                            <asp:Label ID="Label1" runat="server" Text="Asignación Oficial de Cobranza" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex'flex-just-center">
                            <div class="col-3 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-5">
                                        <asp:Label ID="Label2" runat="server" Text="Fecha Inicial Crédito:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtFechaI" runat="server" CssClass="col-5"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="txtFechaI" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:CalendarExtender
                                            ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy"
                                            PopupButtonID="Image3" TargetControlID="txtFechaI">
                                        </asp:CalendarExtender>
                                        <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-5">
                                        <asp:Label ID="Label3" runat="server" Text="Fecha Final Crédito:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtFechaF" runat="server" CssClass="col-5"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaF" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:CalendarExtender ID="txtFechaF_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy"
                                            PopupButtonID="Image4" TargetControlID="txtFechaF">
                                        </asp:CalendarExtender>
                                        <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-2 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-5">
                                        <asp:Label ID="Label4" runat="server" Text="Socio Inicial"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtCodigoI" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-5">
                                        <asp:Label ID="Label5" runat="server" Text="Socio Final"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtCodigoF" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-3 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-10">
                                        <asp:Label ID="Label6" runat="server" Text="Oficial de Cobranza"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:TextBox ID="txtCodOfiCob" runat="server" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="cmbEstadoCon" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbEstadoCon_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-2 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdProcesar" runat="server" OnClick="cmdProcesar_Click" Text="Procesar" CssClass="col-10" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="btnGrabarOfiCobra" runat="server" Text="Asig.Ofi.Cobra." CssClass="col-10" OnClick="btnGrabarOfiCobra_Click" Enabled="False" />
                                </div>
                            </div>
                        </div>

                        <div class="col-10 caja">
                            <div id="divScrollDatos" onscroll="saveScrollPosDatos();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdDatos" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdDatos_RowCommand"
                                    CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSocio" Text='<%# Eval("codigo_socio") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num. Credito">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCredito" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="nombre_socio" HeaderText="Nombres" />
                                        <asp:BoundField DataField="fecha_credito" HeaderText="Fecha Entrega" />
                                        <asp:BoundField DataField="cant_soli" HeaderText="Valor" />
                                        <asp:BoundField DataField="saldo_capital" HeaderText="Valor Pen." />
                                        <asp:BoundField DataField="cod_oficial_cobranza" HeaderText="Ofi.Cobranza" />
                                        <asp:BoundField DataField="nom_usu_cobranza" HeaderText="Nom.Usu.Cobranza" />
                                        <asp:BoundField DataField="seleccion" HeaderText="Seleccion" />
                                        <asp:TemplateField HeaderText="Seleccion">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccion" runat="server" Text="Seleccionar" Checked='<%# DataBinder.Eval(Container.DataItem, "seleccion") == "0" ? true : false %> '
                                                    onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                <%-- .Equals("S") ? true : false     == "0" ? true : false--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-10 flex flex-just-center">
                            <asp:Label ID="lblMenGra" runat="server" Font-Size="Large"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS">
                    <HeaderTemplate>
                        Asignación Masiva
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-center">
                            <asp:Label ID="Label7" runat="server" Text="Asignación Masiva" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex'flex-just-center">
                            <div class="col-3 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-10">
                                        <asp:Label ID="Label8" runat="server" Text="Oficial de Cobranza (Origen):"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:TextBox ID="txtOfiCobOrigen" runat="server" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlOfiCobOrigen" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlOfiCobOrigen_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-10">
                                        <asp:Label ID="Label9" runat="server" Text="Oficial de Cobranza (Destino)"></asp:Label>
                                    </div>
                                    <div class="col-10">
                                        <asp:TextBox ID="txtOfiCobDestino" runat="server" CssClass="col-2"></asp:TextBox>
                                        <asp:DropDownList ID="ddlOfiCobDestino" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlOfiCobDestino_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-2 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="btnGuardarAsignacionMasiva" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarAsignacionMasiva_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

            </asp:TabContainer>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
