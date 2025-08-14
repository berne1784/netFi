<%@ Page Language="C#" Title="Administración Vinculación Empleado Socio" MasterPageFile="~/principal.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ViculacionEmpleadoSocio.aspx.cs" Inherits="Riesgos_ViculacionEmpleadoSocio" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <script src="~/jquery/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= cmdBuscaSocio.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= cmdBuscaSocio.ClientID %>').value = "";
        }

    </script>

    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
      <script type="text/javascript">
          Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
          function EndRequestHandler(sender, args) {
              setScrollPosFactPend();
          }

          function saveScrollPostFactPend() {
              try {
                  document.getElementById("<%=scrollPosFactPend.ClientID%>").value = document.getElementById("divFactPendientes").scrollTop;
              }
              catch (ex) { };
          }
          function setScrollPosFactPend() {
              try {
                  document.getElementById("divFactPendientes").scrollTop = document.getElementById("<%=scrollPosFactPend.ClientID%>").value;
              }
              catch (ex1) { };
          }

         
    </script>
    <input type="hidden" id="scrollPosFactPend" name="scrollPosFactPend" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Administración Vinculación Empleado Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Buscar Socio:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-3" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                PopupControlID="pnlListado" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>
                            <asp:Button ID="cmdBuscaSocio" runat="server" OnClick="cmdBuscaSocio_Click" Style="display: none" />

                            <div id="pnlListado" style="display: none; width: 100%; height: 100vh;">
                                <iframe id="I2"
                                    frameborder="0"
                                    src="ListadoSocioPopupIngre.aspx?tipo=1"
                                    height="400px"
                                    width="700px"
                                    style="width: 100%; height: 100vh;"
                                    scrolling="auto" name="I2"></iframe>
                                <asp:Label ID="lblCedulaSocio" runat="server" Text="" Style="display: none;"></asp:Label>
                                <asp:Label ID="lblCedulaFamiliar" runat="server" Text="" Style="display: none;"></asp:Label>
                            </div>
                            <input id="Hiddeni" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodSocio" runat="server" Enabled="False" ReadOnly="True" CssClass="col-3"></asp:TextBox>
                            <asp:TextBox ID="txtNombSocio" runat="server" CssClass="col-6" ReadOnly="True" ForeColor="#0000CC" Enabled="False"></asp:TextBox>
                            <div class="popup_Buttons" style="display: none">
                                <input id="btnCancel" value="Cancel" type="button" />
                                <input id="btnOkayi" value="Cancel" type="button" />
                                <input id="btnCanceli" value="Cancel" type="button" />
                                <input id="btnOk" value="Cancel" type="button" />
                                <input id="btnCancel1" value="Cancel" type="button" />
                                <input id="btnOkay1" value="Cancel" type="button" />
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Cédula Socio:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCedulaSocio" runat="server" CssClass="col-5" Enabled="False"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="¿Es Vinculado?"></asp:Label>
                        </div>
                        <div class="col-1">
                            <asp:CheckBox ID="chkVinculado" runat="server" AutoPostBack="true" OnCheckedChanged="chkVinculado_CheckedChanged" />
                            <asp:Label ID="lblVinculacionNuevo" runat="server" Style="display: none"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtCodigoTipoCargo" CssClass="col-2" runat="server"></asp:TextBox>
                        <asp:DropDownList ID="ddlTipoCargo" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoCargo_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                        <div class="col-2">
                            <asp:LinkButton ID="lnkEliminarVinculado" runat="server" ForeColor="#cc0000" OnClick="lnkEliminarVinculado_Click" CssClass="txt-small">Eliminar Vinculado</asp:LinkButton>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="Cupo crédito individual: "></asp:Label>
                        </div>
                        <div class="col-1">
                            <asp:CheckBox ID="chkCupoIndividual" AutoPostBack="true" CssClass="txt-small" OnCheckedChanged="chkCupoIndividual_CheckedChanged" runat="server" />
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtValorCupo" CssClass="col-6 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1_txtValorCupo" TargetControlID="txtValorCupo"
                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorCupo">
                            </asp:FilteredTextBoxExtender>
                        </div>
                        <div class="col-2">
                            <asp:LinkButton ID="lnkActualizaCupo" CssClass="txt-small" runat="server" ForeColor="#009900" OnClick="lnkActualizaCupo_Click">Actualizar Cupo</asp:LinkButton>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Nombre Familiar:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombFamiliar" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Cédula Familiar o RUC:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCedulaFamiliar" runat="server" MaxLength="13" ForeColor="#0000CC" CssClass="col-5"  AutoPostBack="True" OnTextChanged="txtcedulaSocio_TextChanged" ValidateRequestMode="Enabled"></asp:TextBox>
                            <asp:Label ID="lblMensaje" runat="server" Style="display: none"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Parentesco:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlParentesco" CssClass="col-5" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap  flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="cmdNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="cmdNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="cmdAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="cmdAgregar_Click" />
                            <asp:Button ID="cmdConsultaVinculados" runat="server" CssClass="col-10" Text="Verificar Socios Vinculados" OnClick="cmdConsultaVinculados_Click" Visible="False" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="cmdRegistraSocioVinculado" runat="server" Text="Guardar " CssClass="col-10" OnClick="cmdRegistraSocioVinculado_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnRestablecer" runat="server" Text="Restablecer" CssClass="col-10 bg-blue-horizon" OnClick="btnRestablecer_Click" />
                        </div>
                        <div class="col-2">
                            <asp:Button ID="btnActualizarInfo" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizarInfo_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div id="divFactPendientes" onscroll="saveScrollPostFactPend();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                        <asp:GridView ID="grdDetalleVinculados"
                            runat="server" AutoGenerateColumns="False"
                            CellPadding="4" ForeColor="#333333" GridLines="None"
                            Width="100%"
                            OnRowCancelingEdit="grdDetalleVinculados_RowCancelingEdit"
                            OnRowDeleting="grdDetalleVinculados_RowDeleting"
                            OnRowUpdating="grdDetalleVinculados_RowUpdating" ToolTip="Detalle de Items"
                            OnRowCommand="grdDetalleVinculados_RowCommand" CssClass="table col-10">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="Cédula">
                                    <EditItemTemplate>
                                        <asp:Label ID="txtCedulaSocio" Text='<%# Bind("CEDULASOCIO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaSocio" Text='<%# Bind("CEDULA_EMPLEADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nombre Socio">
                                    <EditItemTemplate>
                                        <asp:Label ID="txtNombFamiliar" Text='<%# Bind("NOMBRESOCIO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombEmpleado" Text='<%# Bind("NOMBRE_EMPLEADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Familiar">

                                    <ItemTemplate>
                                        <asp:Label ID="lblNombFamiliar" Text='<%# Bind("NOM_FAMILIAR_EMPL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cédula Familiar">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtCedulaFamiliar" Text='<%# Bind("CEDULAFAMILIAR") %>' Width="50px" runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaFamiliar" Text='<%# Bind("CED_FAMILIAR_EMPL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Parentesco">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtParentesco" runat="server" Text='<%# Bind("CODIGO_PARENTESCO") %>'></asp:TextBox>
                                        <asp:TextBox ID="txtDescripcionParentescoGRD" runat="server" Text='<%# Bind("PARENTESCO") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblParentesco" Text='<%# Bind("CODIGO_PARENTESCO") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblDescripcionParentescoGRD" Text='<%# Bind("PARENTESCO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Obs Elimina">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtGRDObservacionEliminar" Height="50px" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ControlStyle-ForeColor="#000066" />

                                <asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ControlStyle-ForeColor="#cc0000"
                                    ShowHeader="True" EditImageUrl="~/icon/edit-undo.png" />
                            </Columns>

                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                            <SelectedRowStyle CssClass="filaSeleccionada" BackColor="#FFFF66" />
                            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                        </asp:GridView>
                    </div>
                    <asp:Label ID="lblGrilla" runat="server" Style="display: none"></asp:Label>
                    <asp:Label ID="lblGrillaEstado" runat="server" Style="display: none"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

