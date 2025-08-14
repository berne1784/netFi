<%@ Page Language="C#" MasterPageFile="~/MasterPopup.master" EnableEventValidation="false"  AutoEventWireup="true" CodeFile="PermisosUsuariosPopup.aspx.cs" Inherits="PermisosUsuarios" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp"%>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1"%>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2"%>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
     <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <link href="../Styles/superb.css" rel="stylesheet" />
    <link href="../Styles/font.css" rel="stylesheet" />
    <script languaje="javascript" type="text/javascript">
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }
        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkayG').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelG').click();
        }
    </script>

    <style type="text/css">
        .tablaOculta tr td, .tablaOculta tr th {
            display: none;
        }

        .tablaOculta tr .mostrarTabla {
            display: table-cell !important;
        }

        .sizeMod a {
            font-size: 13px;
        }

        .colorB a, .colorB p, .colorB label, .colorB span, .colorB i {color: #FFF;}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>

    <script>
         Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCredLiq();
            setScrollPosGrupos();
            setScrollPosUsuarios();
            setScrollPosUsuariosPermisos();
        }

        //---//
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

        //---//
        function saveScrollPosGrupos() {
            try {
                document.getElementById("<%=scrollPosGrupos.ClientID%>").value = document.getElementById("divScrollPosGrupos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosGrupos() {
            try {
                document.getElementById("divScrollPosGrupos").scrollTop =
                   document.getElementById("<%=scrollPosGrupos.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //---//
        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divScrollPosUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divScrollPosUsuarios").scrollTop =
                   document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //---//
        function saveScrollPosUsuariosPermisos() {
            try {
                document.getElementById("<%=scrollPosUsuariosPermisos.ClientID%>").value = document.getElementById("divScrollUsuariosPermisos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuariosPermisos() {
            try {
                document.getElementById("divScrollUsuariosPermisos").scrollTop =
                   document.getElementById("<%=scrollPosUsuariosPermisos.ClientID%>").value;
            }
            catch (ex1) { };
        }

        $(document).ready(function () {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;

                var topH = this.scrollTop;
                var translate2;

                if (topH >= 30) {
                    translate2 = "translate(0," + (this.scrollTop - 30) + "px)";
                } else {
                    translate2 = "translate(0," + this.scrollTop + "px)";
                }

                this.querySelector(".tableHeaderPer").style.transform = translate2;
            });
        });

        function pageLoad() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;

                var topH = this.scrollTop;
                var translate2;

                if (topH >= 30) {
                    translate2 = "translate(0," + (this.scrollTop - 30) + "px)";
                } else {
                    translate2 = "translate(0," + this.scrollTop + "px)";
                }

                this.querySelector(".tableHeaderPer").style.transform = translate2;
            });
        }
    </script>

    <input type="hidden" id="scrollPosCredLiq" name="scrollPosCredLiq" value="0" runat="server" />
    <input type="hidden" id="scrollPosGrupos" name="scrollPosGrupos" value="0" runat="server" />
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <input type="hidden" id="scrollPosUsuariosPermisos" name="scrollPosUsuariosPermisos" value="0" runat="server" />
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
              <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal" style="z-index:100;">
                <div class="modal-container" style="width: 1100px;">
                    <div class="modal-header">
                        <h3>Permisos Usuarios</h3>
                        <span class="fa fa-times-circle modal-close txt-big color-desire" onclick="cancel();"></span>
                    </div>

                    <div class="modal-content">
                        <fieldset class="col-10" style="margin-bottom: 10px;">
                            <legend class="etiquetaCabeceraFormulario">USUARIOS</legend>
                            <div id="divScrollCredLiq" onscroll="saveScrollPosCredLiq();" class="scroll-y col-10 tablaFija" style="overflow-x: hidden; max-height: 135px;">                      
                                <asp:GridView ID="grdUsuarios" runat="server" CssClass="table tablaOculta col-10" OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged">
                                    <Columns>
                                        <asp:BoundField DataField="codigo_usuario" HeaderText="CODIGO" ItemStyle-CssClass="mostrarTabla" HeaderStyle-CssClass="mostrarTabla" />
                                        <asp:BoundField DataField="usuario" HeaderText="NOMBRES" ItemStyle-CssClass="mostrarTabla" HeaderStyle-CssClass="mostrarTabla" />
                                        <asp:BoundField DataField="usu_cedula" HeaderText="CEDULA"  ItemStyle-CssClass="mostrarTabla" HeaderStyle-CssClass="mostrarTabla" />
                                        <asp:BoundField DataField="es_administrador" HeaderText="EST.ADMINISTRADOR" ItemStyle-CssClass="mostrarTabla" HeaderStyle-CssClass="mostrarTabla" />
                                        <asp:BoundField DataField="cambia_permisos" HeaderText="PERMISOS" ItemStyle-CssClass="mostrarTabla" HeaderStyle-CssClass="mostrarTabla" />
                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ItemStyle-CssClass="mostrarTabla sizeMod" HeaderStyle-CssClass="mostrarTabla" />
                                    </Columns>
                                    <HeaderStyle CssClass="table-header tableHeader font-res color-white bg-high-blue"/>
                                    <SelectedRowStyle BackColor="Yellow" />
                                </asp:GridView>  
                            </div>  
                        </fieldset>                    

                        <div class="col-10 flex flex-just-s-between tablaFija" style="margin-bottom: 15px;">
                            <fieldset style="width: calc(50% - 10px);">
                                <legend class="etiquetaCabeceraFormulario">GRUPOS</legend>
                                <div id="divScrollPosGrupos" onscroll="saveScrollPosGrupos();" style="max-height: 160px;" class="col-10 scroll-y tablaFija">
                                    <asp:GridView ID="grdGrupos" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdGrupos_SelectedIndexChanged">
                                        <Columns>
                                            <asp:BoundField DataField="CODIGO_GRUPO" HeaderText="CODIGO" />
                                            <asp:BoundField DataField="NOMBRE_GRUPO" HeaderText="NOMBRE GRUPO" />                                
                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ItemStyle-CssClass="sizeMod" />
                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>            
                                </div>
                            </fieldset> 

                            <fieldset style="width: calc(50% - 10px);">
                                <legend class="etiquetaCabeceraFormulario">REPORTES</legend>
                                <div id="divScrollPosUsuarios" onscroll="saveScrollPosUsuarios();" class="col-10 scroll-y tablaFija" style="max-height: 160px;"> 
                                    <asp:GridView ID="grdReportes" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdReportes_SelectedIndexChanged">
                                        <Columns>
                                            <asp:BoundField DataField="orden" HeaderText="ORDEN">
                                                <HeaderStyle HorizontalAlign="Justify" Height="10px" Width="25px"/>
                                                <ItemStyle HorizontalAlign="Justify" />
                                                </asp:BoundField>
                                
                                            <asp:TemplateField HeaderText="NOMBRE REPORTE">
                                                    <ItemTemplate>
                                                        <asp:label ID="lblgrdNomRep" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre_reporte")%> '></asp:label>                                       
                                                    </ItemTemplate>
                                            </asp:TemplateField>
                                
                                            <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:label ID="lblCodGrupo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_grupo")%> ' Visible="false"></asp:label>  

                                                        <asp:label ID="lblgrdConSQL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "consulta_sql")%> ' Visible="false"></asp:label>
                                    
                                                        <asp:label ID="lblgrdTitRep" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "titulo_reporte")%> '  Visible="false" ></asp:label>                            
                                                    </ItemTemplate>
                                            </asp:TemplateField>                                   
                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ItemStyle-CssClass="sizeMod" />
                                        </Columns>
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader"/>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView> 
                                </div>
                            </fieldset>
                        </div>  

                        <div class="col-10 flex flex-just-s-between">
                            <div class="caja">
                                <asp:Button ID="btnAgreReporte" runat="server" Text="AGREGAR REPORTE" OnClick="btnAgreReporte_Click" CssClass="botonesFormularios" Width="140px" style="margin-bottom: 10px;" />
                                <br />
                                <asp:Button ID="btnElimiReporte" runat="server" Text="ELIMINAR REPORTE" OnClick="btnElimiReporte_Click" CssClass="botonesFormularios" Width="140px" />
                            </div>

                            <div style="width: calc(100% - 180px);">
                                <fieldset class="auto-style40">
                                    <legend class="etiquetaCabeceraFormulario">USUARIOS PERMISOS</legend>
                                    <div id="divScrollUsuariosPermisos" onscroll="saveScrollPosUsuariosPermisos();" style="max-height: 150px;" class="col-10 scroll-y tablaFija">
                                        <asp:GridView ID="grdUsuarioPermiso" runat="server" AutoGenerateColumns="False" PageSize="5" CssClass="table col-10" OnSelectedIndexChanged="grdUsuarioPermiso_SelectedIndexChanged">
                                            <Columns>
                                                <asp:BoundField DataField="codigo_usuario" HeaderText="C.U." />
                                                <asp:BoundField DataField="codigo_grupo" HeaderText="C.G." />
                                                <asp:BoundField DataField="nombregrupo" HeaderText="NOMBRE GRUPO" />
                                                <asp:BoundField DataField="orden" HeaderText="ORDEN" />
                                                <asp:BoundField DataField="nombrereporte" HeaderText="NOMBRE REPORTE" />
                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ItemStyle-CssClass="sizeMod" />
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader bg-high-blue color-white"/>
                                            <SelectedRowStyle BackColor="Yellow" />
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                        </div>

                                <table>
                                    <tr>
                                        <td>

                                            <asp:Label ID="lblCodUsuario" runat="server" Visible="False"></asp:Label>

                                            <asp:Label ID="lblCodGrupo" runat="server" Visible="False"></asp:Label>

                                            <asp:Label ID="lblOrden" runat="server" Visible="False"></asp:Label>

                                            <asp:Label ID="lblCodUsuEli" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblCodGruEli" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblOrdenEli" runat="server" Visible="False"></asp:Label>

                                        </td>
                                    </tr>
                                </table>

                                    <asp:LinkButton ID="LinkButton5" runat="server" Text="...." Style="display: none;"></asp:LinkButton>
                                        <asp:ModalPopupExtender ID="ModalPopupExtenderDG" runat="server" BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCancelDG" Drag="true" OkControlID="btnOkayDG" PopupControlID="PanelDG" TargetControlID="LinkButton5">
                                        </asp:ModalPopupExtender>
                                        <div class="popup_Buttons" style="display: none">
                                            <input id="btnOkayDG" value="Done" type="button" />
                                            <input id="btnCancelDG" value="Cancel" type="button" />
                                        </div>

                                        <div id="PanelDG" style="display: none;">
                                            <iframe id="IframeDG" runat="server" frameborder="0"
                                                height="650px" width="950px" scrolling="auto"></iframe>
                        </div>
                </div>
            </div>

            
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>