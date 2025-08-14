<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="ParametrosVariablesReportePopup.aspx.cs" Inherits="ParametrosVariablesReporte" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp"%>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1"%>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2"%>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="Scripts/ScrollableGridViewPlugin_ASP.NetAJAXmin.js" type="text/javascript"></script>
    <script src="../jquery/jquery.min.js"></script>

    <link href="../Styles/superb.css" rel="stylesheet" />
    <link href="../Styles/font.css" rel="stylesheet" />
    <link href="../Styles/colors.css" rel="stylesheet" />

 <script type="text/javascript">
     function ValidNum(e) {
         var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
         return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
     }
     function mostrarMensaje() {
         window.parent.document.getElementById('btnOkay2').click();
     }
     function cancel() {
         window.parent.document.getElementById('btnCancel2').click();
     }

     function tablaFija() {
         $(".tablaFija").on("scroll", function () {
             var translate = "translate(0," + this.scrollTop + "px)";
             this.querySelector(".tableHeader").style.transform = translate;
         });
     }

     tablaFija();

     function pageLoad() {
         function tablaFija() {
             $(".tablaFija").on("scroll", function () {
                 var translate = "translate(0," + this.scrollTop + "px)";
                 this.querySelector(".tableHeader").style.transform = translate;
             });
         }

         tablaFija();
     }
     
    </script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCredLiq();
        }

        function saveScrollPosCredLiq() {
            try {
                document.getElementById("<%=scrollPosCredLiq.ClientID%>").value = document.getElementById("divScrollCredLiq").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredLiq() {
            try {
                document.getElementById("divScrollCredLiq").scrollTop =
                   document.getElementById("<%=scrollPosCredLiq.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosCredLiq" name="scrollPosCredLiq" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal">
                <div class="modal-container" style="width: 1000px;">
                    <div class="modal-header">
                        <h3>PARAMETROS VARIABLES REPORTE</h3>
                        <span class="fa fa-times-circle color-desire modal-close txt-big" onclick="cancel();"></span>
                    </div>

                    <div class="modal-content flex flex-wrap flex-just-s-between">
                        <fieldset style="width: calc(50% - 10px);">
                            <legend class="etiquetaCabeceraFormulario">LISTADO DE DATOS</legend>
                            <div class="tablaFija col-10 scroll-y" onclick="saveScrollPosCredLiq();" id="divScrollCredLiq" style="max-height: 400px;">
                                <asp:GridView ID="grdDatos" runat="server" CssClass="table col-10" AutoGenerateColumns="False" OnSelectedIndexChanged="grdDatos_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                            <asp:TextBox id="txtCod" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo") %>' Visible="false"></asp:TextBox>                                                           
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="etiqueta" HeaderText="ETIQUETA" />
                                        <asp:BoundField DataField="orden" HeaderText="ORDEN" />
                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                    </Columns>
                                    <RowStyle CssClass="fila" />
                                    <HeaderStyle CssClass="bg-high-blue color-white table-header tableHeader" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" BackColor="Yellow" />
                                </asp:GridView>
                            </div>
                        </fieldset>

                        <fieldset style="width: calc(50% - 10px);">
                            <legend class="etiquetaCabeceraFormulario">INGRESO DE DATOS</legend>
                            <table width="100%">
                                <tr>
                                    <td class="auto-style5">
                                        <asp:Label ID="Label1" runat="server" Text="Codigo : "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCodigo" runat="server" ReadOnly="True"></asp:TextBox>
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style5">
                                        <asp:Label ID="Label2" runat="server" Text="Etiqueta : "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtEtiqueta" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style5">
                                        <asp:Label ID="Label3" runat="server" Text="Nombre Variable : "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtNomVariable" runat="server" Width="200px"></asp:TextBox>
                                        <asp:Button ID="btnVariables" runat="server" OnClick="btnVariables_Click" style="height: 26px" Text="..." CssClass="botonesAbrePopUp" />
                                    </td>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td class="auto-style5"><asp:Label ID="Label6" runat="server" Text="Tipo Variable : "></asp:Label></td>
                                    <td>
                                        <asp:DropDownList ID="ddlTipoVariable" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoVariable_SelectedIndexChanged">
                                            <asp:ListItem>Textos</asp:ListItem>
                                            <asp:ListItem>Numeros</asp:ListItem>
                                            <asp:ListItem>Fechas</asp:ListItem>
                                            <asp:ListItem>Fecha_Hora</asp:ListItem>
                                            <asp:ListItem>Combos</asp:ListItem>
                                            <asp:ListItem>Estaticas</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="auto-style5">
                                        <asp:Label ID="Label7" runat="server" Text="Orden :"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtOrden" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                            </table>
                                    
                            <asp:Panel ID="Panel1" runat="server">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="LinkbtnCodPeriodo" runat="server" OnClick="LinkbtnCodPeriodo_Click" ForeColor="Black">&amp;codPeriodo&amp;</asp:LinkButton>
                                        <asp:Label ID="Label4" runat="server" Text="&&codPeriodo&&" Visible="False"></asp:Label>
                                    </td>
                                    <td align="right">
                                        <asp:Button ID="btnCerrar" runat="server" Text="CERRAR" OnClick="btnCerrar_Click" CssClass="botonesFormularios" Width="100px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="LinkbtnCodEmpresa" runat="server" OnClick="LinkbtnCodEmpresa_Click" ForeColor="Black">&amp;codEmpresa&amp;</asp:LinkButton>
                                        <asp:Label ID="Label5" runat="server" Text="&&codEmpresa&&" Visible="False"></asp:Label>
                                    </td>
                                    <td></td>
                                </tr>
                            </table>
                            </asp:Panel>


                            <asp:Panel ID="Panel2" runat="server">
                                <asp:TabContainer ID="TabCon2" runat="server" style="max-height: 180px;" CssClass="col-10 tabs flex flex-wrap" ActiveTabIndex="0">
                                    <asp:TabPanel ID="TabPan1" runat="server" HeaderText="CONSULTA">
                                        <ContentTemplate>
                                            <div class="col-10" style="margin-bottom: 8px;">
                                                <asp:Button ID="btnProbar" runat="server" Text="PROBAR" OnClick="btnProbar_Click" CssClass="botonesFormularios" Width="100px" />
                                            </div>
                                            <div class="col-10" style="margin-bottom: 8px;">
                                                <asp:Panel ID="Panel3" runat="server">
                                                    <asp:LinkButton ID="lnkbtnCodPeriodo" CssClass="col-10" runat="server" OnClick="lnkbtnCodPeriodo_Click" ForeColor="Black">&amp;codPeriodo&amp;</asp:LinkButton>
                                                    <asp:Label ID="lblCodPeriodo" CssClass="col-10" runat="server" Text="&amp;&amp;codPeriodo&amp;&amp;" Visible="False"></asp:Label>                                                                              
                                                </asp:Panel>
                                            </div>
                                            <div class="col-10">
                                                <asp:TextBox ID="txtConsulta" runat="server" Height="134px" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="RESULTADOS">
                                        <ContentTemplate>
                                            <table width="100%">
                                                <tr>
                                                    <td>                                                                           
                                                        <asp:Label ID="lblError" runat="server" Font-Bold="True" Font-Size="Medium" Visible="False"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="Panel4" runat="server" ScrollBars="Auto" Width="280px" Height="165px">
                                                        <asp:GridView ID="grdProbar" runat="server" CssClass="mGrid">
                                                        </asp:GridView>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                </asp:TabContainer>
                            </asp:Panel>

                            <table width="100%">
                                <tr>
                                    <td>

                                        <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" OnClick="btnNuevo_Click" CssClass="botonesFormularios" Height="30px" Width="100px" />

                                    </td>
                                    <td>

                                        <asp:Button ID="btnGrabar" runat="server" Text="GRABAR" OnClick="btnGrabar_Click" CssClass="botonesFormularios" Height="30px" Width="100px" />

                                    </td>
                                    <td>

                                        <asp:Button ID="btnEliminar" runat="server" Text="ELIMINAR" CssClass="botonesFormularios" Height="30px" OnClick="btnEliminar_Click" Width="100px" />

                                    </td>
                                           
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCodigo" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                            </table> 
                    </fieldset>   
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtenderDG" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancelDG" Drag="true" OkControlID="btnOkayDG" PopupControlID="PanelDG" TargetControlID="LinkButton2">
                    </asp:ModalPopupExtender>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkayDG" value="Done" type="button" />
                        <input id="btnCancelDG" value="Cancel" type="button" />
                    </div>

                    <div id="PanelDG" style="display: none;">
                        <iframe id="IframeDG" runat="server" frameborder="0"
                            height="650px" width="950px" scrolling="auto"></iframe>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>