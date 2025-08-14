<%@ Page Language="C#" Title="Marcaciones de Reloj Biometrico" AutoEventWireup="true" EnableEventValidation="false" MasterPageFile="~/principal.master" CodeFile="MarcacionRelojBiometrico.aspx.cs" Inherits="Nomina_MarcacionRelojBiometrico" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
   
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>

        <script type="text/javascript">


            function check(e) {
                tecla = (document.all) ? e.keyCode : e.which;

                //Tecla de retroceso para borrar, siempre la permite
                if (tecla == 8) {
                    return true;
                }

                // Patrón de entrada, en este caso solo acepta numeros y letras
                patron = /[A-Za-z0-9 ]/;
                tecla_final = String.fromCharCode(tecla);
                return patron.test(tecla_final);
            }

            function letras(e) {
                tecla = (document.all) ? e.keyCode : e.which;

                //Tecla de retroceso para borrar, siempre la permite
                if (tecla == 8) {
                    return true;
                }

                // Patrón de entrada, en este caso solo acepta numeros y letras
                patron = /[A-Za-z ]/;
                tecla_final = String.fromCharCode(tecla);
                return patron.test(tecla_final);
            }

        </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center flex-align-content-center" >

                    <asp:Label ID="Label1" runat="server" Text="MARCACIONES DE RELOJ BIOMETRICO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            
            
            <div class="col-10 flex flex-just-center flex-align-content-center" >

                <div class="col-4 caja" style="style="text-align: right; padding-right: 3%;">

                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="txtBqdTransaccion">Identificación: </asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtReferencia" CssClass="col-8" runat="server" style="width: 100%; margin-right:10%;"  ></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblBqdTransaccion">Sucursal: </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="true" Style="width: 100%;" CssClass="chzn-select input" OnSelectedIndexChanged="ddlSucursal_SelectedIndexChanged" ></asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblUsrReverso" CssClass="fa-text-width: 50%">Rango Fechas: </asp:Label>
                            </td>
                            <td>
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label5" runat="server" Text="Desde:"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtFechaVigIni" runat="server" CssClass="col-6"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskFecha" runat="server" TargetControlID="txtFechaVigIni" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" />
                                    <asp:CalendarExtender ID="txtFechaVigIni_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigIni" />
                                </div>
                                <div class="col-1">
                                    <asp:Label ID="Label6" runat="server" Text="Hasta:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtFechaVigFinal" runat="server" CssClass="col-6"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaVigFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" />
                                    <asp:CalendarExtender ID="txtFechaVigFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigFinal" />
                                </div>
                            </div>
                            </td>
                        </tr>
                        <tr>
                            <td>

                            </td>
                            <td class="col-6" style="margin: auto;padding-top:20px;padding-bottom: 10px;">
                                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-4 flex-align-content-center" OnClick="btnConsultar_Click"/>
                                <asp:Button ID="btnNuevo" runat="server" Text="Nueva Busqueda" CssClass="col-4 flex-align-content-center" OnClick="btnNuevo_Click1"/>
                            </td>
                        </tr>
                    </table>




                </div>


                <div class="col-1 caja flex flex-align-content-center" style="text-align: right; padding-right: 3%;">
                    <table>
                        <tr>
                            <td class="col-2">
                                <asp:Button ID="btnExportPdf" runat="server" Text="Exportar Pdf" CssClass="col-10 flex-align-content-center" OnClick="btnExportPdf_Click"/>
                            </td>                            
                        </tr>
                        <tr>
                            <td class="col-2">
                                <asp:Button ID="btnExportExcel" runat="server" Text="Exportar Excel" CssClass="col-10 flex-align-content-center" OnClick="btnExportExcel_Click"/>
                            </td>
                        </tr>
                    </table>
                </div>


            </div>

            <div class="col-10 flex flex-just-center flex-align-content-center" >                            
                
            </div>
                <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdSDTDATOS" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro."
                        OnRowCommand="grdSDTDATOS_RowCommand" OnRowDataBound="grdSDTDATOS_RowDataBound">

                        <Columns>
                            <asp:TemplateField HeaderText="SUCURSAL">
                                <ItemTemplate>
                                    <asp:Label ID="lblSucursal" Text='<%# Bind ("Sucursal") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CEDULA">
                                <ItemTemplate>
                                    <asp:Label ID="lblCedula" Text='<%# Bind ("Cedula") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="APELLIDOS">
                                <ItemTemplate>
                                    <asp:Label ID="lblApellido" Text='<%# Bind ("Apellidos") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="NOMBRES">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombre" Text='<%# Bind ("Nombres") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                                                        
                            <asp:TemplateField HeaderText="CODIGO_EMPLEADO">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoEmpleado" Text='<%# Bind ("CodigoEmpleado") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="FECHA_MARCACION">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("FechaMarcado") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ENTRADA">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("Entrada") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ENTRADA RELOJ">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("EntradaReloj") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SALIDA_ALMUERZO">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("SalidaAlmuerzo") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SALIDA_ALMUERZO_RELOJ">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("SalidaAlmuerzoReloj") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ENTRADA_ALMUERZO">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("EntradaAlmuerzo") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ENTRADA_ALMUERZO_RELOJ">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("EntradaAlmuerzoReloj") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SALIDA">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("Salida") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SALIDA_RELOJ">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("SalidaReloj") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="MARCACION 5">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("marcacion5") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="MARCACION 6">
                                <ItemTemplate>
                                    <asp:Label ID="lblFecha" Text='<%# Bind ("marcacion6") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            
                        </Columns>
                        
                    </asp:GridView>
                </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>