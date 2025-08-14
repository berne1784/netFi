<%@ Page Title="Ejecutar Reportes Especiales" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ejecutarreporte.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay2() {
            document.getElementById('<%=txtCodigoReporte.ClientID %>').value = window.parent.document.getElementById('hddBusMat').value;
        }
        function Cancelar2() {
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Ejecutar Reportes Especiales" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Inicial:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechaI" runat="server" CssClass="col-7"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaI_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image11"
                                TargetControlID="txtFechaI">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFecha" runat="server" CssClass="col-7"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" Enabled="True" Format="MMMM d, yyyy" PopupButtonID="Image3" TargetControlID="txtFecha">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Código Reporte:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodigoReporte" runat="server" CssClass="col-7"></asp:TextBox>
                            <asp:ImageButton ID="ibBusca" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/gtk-find.png" OnClick="ibBusca_Click" Width="26px" />
                            <input id="hddBusMat" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Consilidado:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:CheckBox ID="chkConsolidado" runat="server" TextAlign="Left" />
                        </div>
                    </div>

                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:Button ID="cmdVerPantalla" runat="server" OnClick="cmdVerPantalla_Click" Text="Ver Pantalla" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdExcel" runat="server" Text="Excel" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdPDF" runat="server" OnClick="cmdPDF_Click" Text="PDF" CssClass="col-10" />
                    </div>
                </div>
                <div class="col-8 caja">
                    <asp:Panel ID="pnlVer" runat="server">
                        <div style="width: 100%; height: 303px; overflow: scroll;">
                            <asp:GridView ID="grdReporte" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server" Width="100%">
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlImprimir" runat="server">
                        <div class="col-10">
                            <iframe id="IframeImprimir" runat="server"
                                style="height: 400px;" class="col-19"></iframe>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel2" Drag="true"
                OkControlID="btnOkay2" OnOkScript="NewExpanseOkay2();" OnCancelScript="Cancelar2();"
                PopupControlID="pnlRetencion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>

            <div id="pnlRetencion" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    style="height: 550px; width: 1000px;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

