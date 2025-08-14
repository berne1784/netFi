<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="reportesTransa.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register src="UserControls/SINOMessageBox.ascx" tagname="SINOMessageBox" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
  
    <%-- Add Reference to jQuery at Google CDN --%>
          <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>


     <style type="text/css">
        .botonesFormularios2{
            background: #F7BE81;            
            -moz-background: linear-gradient(to bottom, #F5D0A9 0%, #FF8000 100%) repeat scroll 0 0 transparent;
            -webkit-background: linear-gradient(to bottom, #F5D0A9 0%, #FF8000 100%) repeat scroll 0 0 transparent;
            -o-background: linear-gradient(to bottom, #F5D0A9 0%, #FF8000 100%) repeat scroll 0 0 transparent;
            border: 1px solid #8E8F95;
            border-radius: 4px 4px 4px 4px;
            -webkit-border-radius:4px 4px 4px 4px;
            -moz-border-radius:4px 4px 4px 4px;
            -o-border-radius:4px 4px 4px 4px;
            box-shadow: 0 2px 0 rgba(0, 0, 0, 0.1);
            font-size: 1.2em;
            font-weight: bold;
            height: 30px;
            margin: 0 10px 10px 0;
            padding: 0;
            text-align: center;
            text-shadow: 0 1px 0 rgba(255, 255, 255, 0.5);
            -moz-text-shadow: 0 1px 0 rgba(255, 255, 255, 0.5);
            -webkit-text-shadow: 0 1px 0 rgba(255, 255, 255, 0.5);
            -o-text-shadow: 0 1px 0 rgba(255, 255, 255, 0.5);
            width: 100px;
            cursor: pointer;
        }
    
    
        .style1
        {
            height: 136px;
        }
    
       .itemMenuSelec
        {    
                   
        color:#ffffff;
        } 
        
        .itemMenuSelec:hover
        {         
        background-color: #F3F781;           
        color:#000000;
        } 
    
    </style>

      <script language="javascript" type="text/javascript">
          document.onkeypress = KeyPressed;
          function KeyPressed(e)
          { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


          function NewExpanseOkay() {

              document.getElementById('<%=txtSocD1.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
                __doPostBack("<%= Button1.UniqueID %>", "");
            }

            function Cancelar() {
                document.getElementById('<%=txtSocD1.ClientID %>').value = "";

            }

          function NewExpanseOkay2() {

              document.getElementById('<%=txtSocH1.ClientID %>').value = window.parent.document.getElementById('Hidden2').value;
               __doPostBack("<%= Button1.UniqueID %>", "");
           }

           function Cancelar2() {
               document.getElementById('<%=txtSocH1.ClientID %>').value = "";

            }



          ////////////IMPRESIONES NEO

          var wcppGetPrintersDelay_ms = 5000; //5 sec

          function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                // alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                // $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }


        </script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

      <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
   
      <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
    <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
   
    <fieldset>
        <legend class="etiquetaCabeceraFormulario">REPORTES DE TRANSACCIONES</legend>
   

    <table width="100%">
        <tr>
            <td class="etiquetaFormulario">               
                

                <asp:RadioButton ID="rdTranNorm" runat="server" Text="Transacciones Normales" GroupName="g1" AutoPostBack="True" Checked="True" OnCheckedChanged="rdTranNorm_CheckedChanged"/>
            </td>

           



            <td class="etiquetaFormulario">                              
               
                <asp:RadioButton ID="rdOtrTran" runat="server" Text="Otras Transaccioones" GroupName="g1" AutoPostBack="True" OnCheckedChanged="rdOtrTran_CheckedChanged"/>
            </td>
        </tr>       

    </table>



    <table width="100%">

        <tr>
            <th scope="col" class="etiquetaCabeceraDosTabla"><asp:Label ID="Label1" runat="server" Text="SOCIOS"></asp:Label></th>
            <th scope="col" class="etiquetaCabeceraDosTabla"  id="k2" runat="server" ><asp:Label ID="Label2" runat="server" Text="CLASE DE PERSONAS"></asp:Label></th>
            <th scope="col" class="etiquetaCabeceraDosTabla">SUCURSALES</th>
        </tr>

        <tr>
            <td>              
               
                <table id="tsoc" runat="server">
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtSocD1" runat="server" Width="30px" CssClass="configuracionControles" AutoPostBack="True" OnTextChanged="txtSocD1_TextChanged"></asp:TextBox>
                        </td>

                        <td>
                            <asp:TextBox ID="txtSocD2" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" ></asp:TextBox>
                        </td>

                        <td>
                            <asp:LinkButton ID="lnkSocio" runat="server" style="display:none">.....</asp:LinkButton>
                                              <asp:LinkButton ID="lnkSocio0" 
                                                    CssClass="botonesAbrePopUp"
                                                    runat="server"                            
                                                    OnClick="lnkSocio0_Click">...</asp:LinkButton>
                     
                             <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender" 
                                    runat="server" 
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" 
                                    OkControlID="btnOkay" 
                                    TargetControlID="lnkSocio" 
                                    PopupControlID="Panel1" 
                                    Drag="true" 
                                    OnCancelScript="Cancelar();" 
                                    OnOkScript="NewExpanseOkay();">
                             </asp:ModalPopupExtender>
                     
                             <input id="Hidden1" type="hidden" />                  
                        </td>

                       
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtSocH1" runat="server" Width="30px" CssClass="configuracionControles" AutoPostBack="True" OnTextChanged="txtSocH1_TextChanged"></asp:TextBox>
                        </td>

                        <td>
                            <asp:TextBox ID="txtSocH2" runat="server" Width="200px" CssClass="configuracionControles"></asp:TextBox>
                        </td>

                          <td>
                            <asp:LinkButton ID="lnkSocio1" runat="server" style="display:none">.....</asp:LinkButton>
                                              <asp:LinkButton ID="lnkSocio2" 
                                                    CssClass="botonesAbrePopUp"
                                                    runat="server"                            
                                                    OnClick="lnkSocio2_Click">...</asp:LinkButton>
                     
                             <asp:ModalPopupExtender ID="lnkSocio2_ModalPopupExtender" 
                                    runat="server" 
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel2" 
                                    OkControlID="btnOkay2" 
                                    TargetControlID="lnkSocio1" 
                                    PopupControlID="Panel2" 
                                    Drag="true" 
                                    OnCancelScript="Cancelar2();" 
                                    OnOkScript="NewExpanseOkay2();">
                             </asp:ModalPopupExtender>
                     
                             <input id="Hidden2" type="hidden" />                  
                        </td>
                    </tr>
                </table>
                
            </td>

            <td>
                
               
                <table id="tclasepersona" runat="server">
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtClaseP" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtClaseP_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            
                            <asp:DropDownList ID="cmbClaseP" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbClaseP_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtClaseP1" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtClaseP1_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>                            
                            <asp:DropDownList ID="cmbClaseP1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbClaseP1_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>
                </table>
                

            </td>
       
            
            
        
            <td>
              
               
                <table>
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtSucursal" runat="server" Width="30px" CssClass="configuracionControles" AutoPostBack="True" OnTextChanged="txtSucursal_TextChanged"></asp:TextBox>
                        </td>

                        <td>                            
                            <asp:DropDownList ID="cmbSucursal" runat="server" Width="200px" CssClass="configuracionControles" OnSelectedIndexChanged="cmbSucursal_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtSucursal1" runat="server" Width="30px" CssClass="configuracionControles" AutoPostBack="True" OnTextChanged="txtSucursal1_TextChanged"></asp:TextBox>
                        </td>

                        <td>
                            <asp:DropDownList ID="cmbSucursal1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbSucursal1_SelectedIndexChanged"></asp:DropDownList>
                        </td>
                    </tr>
                </table>
               
            </td>

           
        </tr>
    </table>


    <table width="100%">

         <tr>
            <th scope="col" id="k1" runat="server" class="etiquetaCabeceraDosTabla">
                USUARIOS</th>
            <th scope="col" class="etiquetaCabeceraDosTabla">MONEDAS</th>
            <th scope="col" class="etiquetaCabeceraDosTabla" id="k3" runat="server" ><asp:Label ID="Label3" runat="server" Text="TIPOS DE CLIENTE"></asp:Label></th>
        </tr>

        <tr>
            <td>
              
               
                <table>
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtUsuarios" runat="server" Width="30px" CssClass="configuracionControles" AutoPostBack="True" OnTextChanged="txtUsuarios_TextChanged"></asp:TextBox>
                        </td>

                        <td>
                            <asp:DropDownList ID="cmbUsuarios" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbUsuarios_SelectedIndexChanged" ></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtUsuarios1" runat="server" Width="30px" CssClass="configuracionControles" AutoPostBack="True" OnTextChanged="txtUsuarios1_TextChanged"></asp:TextBox>
                        </td>

                        <td>
                            <asp:DropDownList ID="cmbUsuarios1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbUsuarios1_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>
                </table>
                
            </td>

            <td>
               
               
                <table>
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtMoneda" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtMoneda_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>                            
                            <asp:DropDownList ID="cmbMoneda" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged" ></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtMoneda1" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtMoneda1_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            <asp:DropDownList ID="cmbMoneda1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbMoneda1_SelectedIndexChanged" ></asp:DropDownList>
                        </td>
                    </tr>
                </table>
               

            </td>
      
            <td>              
               
                <table id="ttipocliente" runat="server">
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtTipoCli" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtTipoCli_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            <asp:DropDownList ID="cmbTipoCli" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoCli_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtTipoCli1" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtTipoCli1_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>                            
                            <asp:DropDownList ID="cmbTipoCli1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoCli1_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>
                </table>
               
            </td>
           
        </tr>

        <tr>
            <th scope="col" class="etiquetaCabeceraDosTabla"  id="k4" runat="server" ><asp:Label ID="Label4" runat="server" Text="PRODUCTOS POR CLIENTES"></asp:Label></th>
            <th scope="col" class="etiquetaCabeceraDosTabla">TRANSACCIONES</th>
            <th scope="col" class="etiquetaCabeceraDosTabla">CONCEPTOS</th>
        </tr>

         <tr>
            <td>
               
               
                <table id="tproducto" runat="server">
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtProducto" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtProducto_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            <asp:DropDownList ID="cmbProducto" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged" ></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtProducto1" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtProducto1_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            <asp:DropDownList ID="cmbProducto1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbProducto1_SelectedIndexChanged" ></asp:DropDownList>
                        </td>
                    </tr>
                </table>
               
            </td>

            <td>
             
               
                <table>
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtTransa" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtTransa_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            
                            <asp:DropDownList ID="cmbTransa" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbTransa_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtTransa1" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtTransa1_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>                            
                            <asp:DropDownList ID="cmbTransa1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbTransa1_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>
                </table>
              

            </td>
      
            <td>
              
               
                <table>
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>

                        <td>
                            <asp:TextBox ID="txtConcepto" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtConcepto_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            
                            <asp:DropDownList ID="cmbConcepto" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbConcepto_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>

                        <td>
                            <asp:TextBox ID="txtConcepto1" runat="server" Width="30px" CssClass="configuracionControles" OnTextChanged="txtConcepto1_TextChanged" AutoPostBack="True"></asp:TextBox>
                        </td>

                        <td>
                            
                            <asp:DropDownList ID="cmbConcepto1" runat="server" Width="200px" CssClass="configuracionControles" AutoPostBack="True" OnSelectedIndexChanged="cmbConcepto1_SelectedIndexChanged"  ></asp:DropDownList>
                        </td>
                    </tr>
                </table>
               
            </td>
           
        </tr>
    </table>

    <table width="100%">
        <tr>
            <th scope="col" class="etiquetaCabeceraDosTabla">ORDENADO POR</th>
            <th scope="col" class="etiquetaCabeceraDosTabla">TOTALIZADO POR</th>
            <th scope="col" class="etiquetaCabeceraDosTabla">RANGO DE FECHAS</th>
            <th scope="col" class="etiquetaCabeceraDosTabla">IMPRESIÓN</th>
        </tr>


         <tr>
            <td>
               
                <table>
                    <tr>
                        <td>
                            <asp:DropDownList ID="ddlOrdena1" runat="server">
                                <asp:ListItem>fecha</asp:ListItem>
                                <asp:ListItem>socio</asp:ListItem>
                                <asp:ListItem>usuario</asp:ListItem>
                                <asp:ListItem>moneda</asp:ListItem>
                                <asp:ListItem>producto</asp:ListItem>
                                <asp:ListItem>clase persona</asp:ListItem>
                                <asp:ListItem>codigo transaccion</asp:ListItem>
                                <asp:ListItem>concepto transaccion</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td>
                            <asp:DropDownList ID="ddlOrdena2" runat="server">
                                <asp:ListItem>fecha</asp:ListItem>
                                <asp:ListItem>socio</asp:ListItem>
                                <asp:ListItem>usuario</asp:ListItem>
                                <asp:ListItem>moneda</asp:ListItem>
                                <asp:ListItem>producto</asp:ListItem>
                                <asp:ListItem>clase persona</asp:ListItem>
                                <asp:ListItem>codigo transaccion</asp:ListItem>
                                <asp:ListItem>concepto transaccion</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td>
                            <asp:DropDownList ID="ddlOrdena3" runat="server">
                                <asp:ListItem>fecha</asp:ListItem>
                                <asp:ListItem>socio</asp:ListItem>
                                <asp:ListItem>usuario</asp:ListItem>
                                <asp:ListItem>moneda</asp:ListItem>
                                <asp:ListItem>producto</asp:ListItem>
                                <asp:ListItem>clase persona</asp:ListItem>
                                <asp:ListItem>codigo transaccion</asp:ListItem>
                                <asp:ListItem>concepto transaccion</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>

                     <tr>
                        <td>
                            <asp:DropDownList ID="ddlOrdena4" runat="server">
                                <asp:ListItem>fecha</asp:ListItem>
                                <asp:ListItem>socio</asp:ListItem>
                                <asp:ListItem>usuario</asp:ListItem>
                                <asp:ListItem>moneda</asp:ListItem>
                                <asp:ListItem>producto</asp:ListItem>
                                <asp:ListItem>clase persona</asp:ListItem>
                                <asp:ListItem>codigo transaccion</asp:ListItem>
                                <asp:ListItem>concepto transaccion</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>

                
                    
                </table>                
                
               
            </td>

            <td>
               
               
               <asp:GridView ID="GridView2" runat="server" CssClass="configuracionControles"></asp:GridView>
               
            </td>
      
            <td>
              
               
                <table>
                    <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Desde:
                        </td>
                                              

                        <td>
                            <asp:TextBox ID="txtFecDe" runat="server" Width="80px" CssClass="configuracionControles"></asp:TextBox>

                              <asp:MaskedEditExtender ID="txtFecDe_MaskedEditExtender"
                                    Mask="99/99/9999"
                                    MaskType="Date" 
                                    runat="server" TargetControlID="txtFecDe">
                                </asp:MaskedEditExtender>

                                <asp:CalendarExtender ID="txtFecDe_CalendarExtender" runat="server" 
                                    Format="dd/MM/yyyy" 
                                    PopupButtonID="Image1"
                                    TargetControlID="txtFecDe">
                                </asp:CalendarExtender>

                                <asp:Image ID="Image1" runat="server" 
                                ImageUrl="~/Images/Calendar_scheduleHS.png" />

                        </td>

                        <td class="etiquetaFormulario" style="text-align:right;">
                            <asp:CheckBox ID="chkTotales" runat="server" Text="Solo Totales" />
                            
                        </td>
                       
                    </tr>

                     <tr>
                        <td class="etiquetaFormulario" style="text-align:right;">
                            Hasta:
                        </td>
                         
                        <td>
                            <asp:TextBox ID="txtFecHasta" runat="server" Width="80px" CssClass="configuracionControles"></asp:TextBox>

                              <asp:MaskedEditExtender ID="txtFecHasta_MaskedEditExtender"
                                    Mask="99/99/9999"
                                    MaskType="Date" 
                                    runat="server" TargetControlID="txtFecHasta">
                                </asp:MaskedEditExtender>

                                <asp:CalendarExtender ID="txtFecHasta_CalendarExtender" runat="server" 
                                    Format="dd/MM/yyyy" 
                                    PopupButtonID="Image2"
                                    TargetControlID="txtFecHasta">
                                </asp:CalendarExtender>

                                <asp:Image ID="Image2" runat="server" 
                                ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </td>

                         <td>
                            <asp:Button ID="Button11" runat="server" Text="IMPRIMIR REPORTE" CssClass="botonesFormularios" Width="150px" Height="30px" OnClick="Button11_Click"/>
                        </td>

                       




                    </tr>



                   
                </table>
               
            </td>

             <td>
                   <table>
                              

                                  <tr>
                                    
                                     <td>
                                                   
                                        <label class="checkbox">
                                            <input type="checkbox" id="useDefaultPrinter" checked="checked" /> <strong>Impresora por defecto</strong>
                                        </label>
                                        <div id="loadPrinters">
                                                                            
                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px"  CssClass="botonesFormularios"/>
                    
                                       
                                         </div>

                                           <hr />
                                        <asp:CheckBox ID="chkImpD" runat="server" Text="Impresión Directa" Checked="True" Enabled="False" />

                                     </td>      
                                    <td>         
                                        <div id="installedPrinters" style="visibility:hidden">
                                        <br />
                                        <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                        <select name="installedPrinterName" id="installedPrinterName"></select>
                                        </div>

                                        <br /><br />
                                        <input id="Button1" type="button" style="font-size:1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false"/>
                                             
                                         
                                            
                                    </td>                        
                                </tr>
                            
                            </table>

             </td>
           
        </tr>


    </table>


   </fieldset>

    <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />          
            </div>

<div id="Panel1" style="display: none;">
             <iframe id="frameeditexpanse" 
                frameborder="0" 
                src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=1&tipopersona=0"
                height="400px" width="700px" scrolling="auto"></iframe>
            </div>


<div id="Panel2" style="display: none;">
             <iframe id="Iframe1" 
                frameborder="0" 
                src="ListadoSocioPopupD.aspx?tipo=0&producto=1&moneda=1&tipopersona=0"
                height="400px" width="700px" scrolling="auto"></iframe>
            </div>




</asp:Content>

