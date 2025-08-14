<%@ Page Language="C#" Title="PreguntasValidacion" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="PreguntasValidacion.aspx.cs" Inherits="ContactCenter_PreguntasValidacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setscrollPreguntas();
            setscrollHistorial();
        }
        /******************************************/

        /*****************************************/
        function savescrollPreguntas() {
            try {
                document.getElementById("<%=scrollPreguntas.ClientID%>").value = document.getElementById("divScrollPreguntas").scrollTop;
            }
            catch (ex) { };
        }
        function setscrollPreguntas() {
            try {
                document.getElementById("divScrollPreguntas").scrollTop =
                   document.getElementById("<%=scrollPreguntas.ClientID%>").value;
            }
            catch (ex1) { };
        }

        function savescrollHistorial() {
            try {
                document.getElementById("<%=scrollHistorial.ClientID%>").value = document.getElementById("divscrollHistorial").scrollTop;
            }
            catch (ex) { };
        }
        function setscrollHistorial() {
            try {
                document.getElementById("divscrollHistorial").scrollTop =
                    document.getElementById("<%=scrollHistorial.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
<input type="hidden" id="scrollPreguntas" name="scrollPreguntas" value="0" runat="server" />

    <input type="hidden" id="scrollHistorial" name="scrollHistorial" value="0" runat="server" />

    <div style="display: none">
                   <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                   <asp:Label ID="lblTipoPersona" runat="server"></asp:Label> 
               </div>


        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">

                
               

                 <asp:TabPanel ID="tabpreguntas" runat="server" HeaderText="PREGUNTAS DE VALIDACION">
                    <HeaderTemplate>
                        PREGUNTAS PERSONALES
                    </HeaderTemplate>
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-4 caja">                             
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Información del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 20px">
                                    <div class="col-5" style="text-align: right; padding-right: 3%;">
                                        <asp:Label ID="Label4" runat="server" Text="Cédula/RUC/Pasaporte:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtidIdentificacion" CssClass="col-8" MaxLength="30" runat="server" style="width: 70%;"></asp:TextBox>
                                    </div>
                                </div>
                                 <div class="col-6" style="margin: auto;padding-top: 20px;padding-bottom: 10px;">
                                    <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-10 txt-small" OnClick="btnConsultar_Click"/>
                                </div>
                            </div>                            
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div id="divScrollPreguntas" class="tablaFija" onscroll="savescrollPreguntas();" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdPreguntasSocio" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ninguna pregunta...">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <Columns>

                                         <asp:TemplateField HeaderText="# Pregunta" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblidPreguntasSocio" Text='<%# Bind ("ID_PREGUNTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Pregunta Obligatoria" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblidPreguntaObli" Text='<%# Bind ("OBLIGATORIA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Pregunta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPreguntagrdPreguntasSocio" Text='<%# Bind ("PREGUNTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Repuesta">
                                            <ItemTemplate>
                                                 <asp:Label ID="lblRespuestagrdPreguntasSocio" Text='<%# Bind ("RESPUESTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>      
                                        
                                         <asp:TemplateField HeaderText="Respuesta Correcta" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:RadioButton ID="chkSeleccionaRC" runat="server" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small"/>
                                                </ItemTemplate>
                                         </asp:TemplateField>  
                                        
                                         <asp:TemplateField HeaderText="Respuesta Incorrecta" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:RadioButton ID="chkSeleccionaRI" runat="server" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small"/>
                                                </ItemTemplate>
                                         </asp:TemplateField>  

                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-4 caja">
                                 <div class="col-6" style="margin: auto;padding-top: 20px;padding-bottom: 10px;">
                                    <asp:Button ID="btnGuardarRespuesta" runat="server" Text="Guardar" CssClass="col-10 txt-small" OnClick="btnGuardarRespuestas_Click"/>
                                </div>
                            </div>                            
                        </div>

                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label1" runat="server" Text="Historial de los últimos 3 meses" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                        <div class="col-10" style="margin-top: 5px">
                    <div id="divscrollHistorial" class="tablaFija" onscroll="savescrollHistorial();" style="height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdSDTHISTORIAL" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                            <Columns>
                                            <asp:TemplateField HeaderText="Pregunta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPreguntaSDTHISTORIAL" Text='<%# Bind ("PREGUNTA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Respuesta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRespuestaSDTHISTORIAL" Text='<%# Bind ("RESPUESTA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Llamada">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaSDTHISTORIAL" Text='<%# Bind ("FECHA_RESPUESTA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario Contact Atendió">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUsuarioSDTHISTORIAL" Text='<%# Bind ("USUARIO_SISTEMA") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Codigo Usuario Contact" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSDTHISTORIAL" Text='<%# Bind ("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                        </Columns>
                                    </asp:GridView>
                                </div>
    </div>
                         </ContentTemplate>
                     </asp:TabPanel>

                 <asp:TabPanel ID="tabPreguntasSINO" runat="server" HeaderText="PREGUNTAS DE VALIDACION">
                    <HeaderTemplate>
                        PREGUNTAS DE SEGURIDAD
                    </HeaderTemplate>
                     <ContentTemplate>

                          <div class="col-10" style="margin-top: 5px">
                            <div id="divScroll" class="tablaFija" onscroll="savescrollPreguntas();" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdPREGUNTASINO" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ninguna pregunta...">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <Columns>

                                         <asp:TemplateField HeaderText="# Pregunta" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblidPreguntasID" Text='<%# Bind ("ID_PREGUNTASINO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PreguntaTipo" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblidPreguntaTipo" Text='<%# Bind ("TIPO_SCRIPT") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Respuesta" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblidRespuestaSQL" Text='<%# Bind ("RESPUESTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        
                                        <asp:TemplateField HeaderText="Pregunta SQL" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblidPreguntaSQL" Text='<%# Bind ("SQL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Pregunta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPreguntagrdPreguntasSINO" Text='<%# Bind ("PREGUNTA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        
                                         <asp:TemplateField HeaderText="SI" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                      <asp:RadioButton ID="chkSeleccionaSI" runat="server" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small"/>
                                                </ItemTemplate>
                                         </asp:TemplateField>  
                                        
                                         <asp:TemplateField HeaderText="NO" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                     <asp:RadioButton ID="chkSeleccionaNO" runat="server" GroupName="tipovivi" AutoPostBack="True" CssClass="txt-small"  />
                                                </ItemTemplate>
                                         </asp:TemplateField>  
                                    </Columns>
                                    <FooterStyle CssClass="pieTabla" />
                                    <PagerStyle CssClass="paginadorTabla" />
                                    <SelectedRowStyle CssClass="filaSeleccionada" />
                                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                </asp:GridView>
                            </div>
                        </div>

                         <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-4 caja">
                                 <div class="col-6" style="margin: auto;padding-top: 20px;padding-bottom: 10px;">
                                    <asp:Button ID="btnRespuestasSINO" runat="server" Text="Validar" CssClass="col-10 txt-small" OnClick="btnGuardarRespuestasSINO_Click"/>
                                </div>
                            </div>                            
                        </div>

                     </ContentTemplate>

                 </asp:TabPanel>

            </asp:TabContainer>

        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>