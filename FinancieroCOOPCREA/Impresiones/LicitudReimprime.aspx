<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LicitudReimprime.aspx.cs" Inherits="rptImprConcep" %>


<%--<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>--%>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">


.modalPopup {
	    border: 3px solid Gray;
            background-color:#ffffdd;
	        padding:3px;
	}

.modalPopup {
	background-color:#ffffdd;
	border-width:3px;
	border-style:solid;
	border-color:Gray;
	padding:3px;
	width:250px;
}

.modalPopup p {
    padding: 5px;
}

.modalPopup p {
    padding: 5px;
}

p
{
    margin-bottom: 10px;
    line-height: 1.6em;
}
        .popup_Container {
	        background-color:#fffeb2;
	        border:2px solid #000000;
	        padding: 0px 0px 0px 0px;
        }        
        .popup_Titlebar {
	        background: url(../Images/titlebar_bg.jpg);
	        height: 29px;
        }
        .ModalPopupBG
        {
	        background-color: #666699;
	        filter: alpha(opacity=50);
	        opacity: 0.7;
        }
        .TitlebarLeft 
        {
	        float:left;
	        padding-left:5px;
	        padding-top:5px;
	        font-family:Arial, Helvetica, sans-serif;
	        font-weight:bold;
	        font-size:12px;
	        color:#FFFFFF;
        }
        .TitlebarRight 
        {
	        background:url(../Images/cross_icon_normal.png);
	        background-position:right;
	        background-repeat:no-repeat;
	        height:15px;
	        width:16px;
	        float:right;
	        cursor:pointer;
	        margin-right:5px;
	        margin-top:5px;
        }    


        #Iframe2 {
            height: 378px;
        }


        </style>


    <script language="javascript" type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCancelC').click();
        }
    </script>

</head>
<body style="height: 319px">
    <form id="form1" runat="server">
        <div  style="height: 315px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>


            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                    <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Edit Expanse
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                        </div>
                    </div>

                    <table border=0 style="width:100%;">
                        <tr>
                            <td>
                                <asp:Label ID="txtCodigoSocio" runat="server" Style="display: none"></asp:Label>
                                <br />
                                <asp:Label ID="lblbandera" runat="server" Text="lblbandera" Style="display: none"></asp:Label>
                                <asp:Label ID="lblSaldoTransa" runat="server" Text="lblSaldoTransa" Style="display: none"></asp:Label>
                                <asp:Label ID="lblCodMoneda" runat="server" Text="lblCodMoneda" Style="display: none"></asp:Label>
                                <asp:Label ID="lblCuenNumCuenta" runat="server" Text="lblCuenNumCuenta" Style="display: none"></asp:Label>
                                <asp:Label ID="lblProducto" runat="server" Text="lblProducto" Style="display: none"></asp:Label>
                                <asp:Label ID="lblSecuencia" runat="server" Text="lblSecuencia" Style="display: none"></asp:Label>
                                <asp:Label ID="lblFechaImp" runat="server" Text="lblFechaImp" Style="display: none"></asp:Label>
                                <asp:Label ID="lblefectivocheque" runat="server" Text="lblFechaImp" Style="display: none"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table>
                                    <tr>
                                        <td class="auto-style13" colspan="4" style="color: #FF0000">
                                            IDENTIFICACION DEL BENEFICIARIO DE LA TRANSACCION</td>
                                        <td class="auto-style12" colspan="2">
                                            &nbsp;</td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style23" colspan="3"></td>
                                        <td class="auto-style24"></td>
                                        <td class="auto-style19"></td>
                                        <td class="auto-style19"></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style21">Nombre o Razón Social :&nbsp;
                                            <asp:TextBox ID="txtRazonSocial" runat="server" style="margin-left: 0px" Width="266px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style21">CC/CI/RUC/Pasaporte<br />
                                            <asp:TextBox ID="txtRuc" runat="server" style="margin-left: 0px" Width="108px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style28">
                                            Ciudad<br />
                                            <asp:TextBox ID="txtCiudad" runat="server" Width="108px" Enabled="False" EnableTheming="True"></asp:TextBox>
                                        </td>
                                        <td class="auto-style25">
                                            <br />
                                        </td>
                                        <td class="style6">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style21">
                                            Dirección :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="txtDireccion" runat="server" style="margin-bottom: 0px" Width="341px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style21">Nombre del Rep Legal<asp:TextBox ID="txtRepresentanteLegal" runat="server" Width="194px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style28">
                                            Telefono<br />
                                            <asp:TextBox ID="txtTelefono" runat="server" Width="110px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style25">
                                            <br />
                                        </td>
                                        <td>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style21" colspan="3">
                                            <table style="width: 896px">
                                                <tr>
                                                    <td class="auto-style8">
                                                        Actividad Económica:
                                                        <br />
                                                        <asp:TextBox ID="txtCodSubActi" runat="server" AutoPostBack="True" CssClass="configuracionControles" Height="16px" Width="25px" Enabled="False"></asp:TextBox>
                                                        &nbsp;<asp:TextBox ID="txtDescSector" runat="server" Width="130px" Enabled="False"></asp:TextBox>
                                                        &nbsp;&nbsp;<%--<asp:Button ID="brnSector" runat="server" CssClass="botonesAbrePopUp" OnClick="brnSector_Click" Text="..." />--%>&nbsp;&nbsp;&nbsp; </td>
                                                    <td class="auto-style27">Industria Nivel Act.
                                                        <br />
                                                        <asp:TextBox ID="txtSubCod" runat="server" Width="40px" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlSubCodOcupaInd" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnTextChanged="ddlSubCodOcupaInd_TextChanged" Width="90px" Enabled="False">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td class="auto-style20">
                                                        <br />
                                                        <asp:TextBox ID="txtDesOcupa" runat="server" Width="42px" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlDesOcupaInd" runat="server" AutoPostBack="True" CssClass="configuracionControles" Height="20px" Width="100px" OnTextChanged="ddlDesOcupaInd_TextChanged" Enabled="False">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Profesión :<br />
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                        <asp:TextBox ID="txtProfesionSocio1" runat="server" AutoPostBack="True" CssClass="configuracionControles" OnTextChanged="txtProfesionSocio1_TextChanged" Width="21px" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlProfesionSocio2" runat="server" AutoPostBack="True" CssClass="configuracionControles" Height="18px" OnTextChanged="ddlProfesionSocio2_TextChanged" Width="117px" Enabled="False">
                                                        </asp:DropDownList>
                                                        &nbsp;&nbsp;
                                                        </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td class="auto-style25">
                                            <br />


                                        </td>
                                        <td class="auto-style57"><br />
 
                                        </td>

                                        <td>&nbsp;</td>

                                        
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style21" colspan="3">Nombre Empresa o Lugar de trabajo :
                                            <asp:TextBox ID="txtLugTrabajo" runat="server" Width="204px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style25">&nbsp;</td>
                                        <td class="style6">&nbsp;</td>
                                        <td>&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style21" colspan="3">
                                            Dirección :&nbsp;&nbsp;&nbsp;
                                            <asp:TextBox ID="txtDireccTrabajo" runat="server" Width="357px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style25">&nbsp;</td>
                                        <td class="style6">&nbsp;</td>
                                        <td>&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style21" colspan="3">&nbsp;</td>
                                        <td class="auto-style25">&nbsp;</td>
                                        <td class="style6">&nbsp;</td>
                                        <td>&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style17" colspan="4" style="color: #FF0000">IDENTIDAD DE LA PERSONA QUE REALIZA LA TRANSACCION</td>
                                        <td class="auto-style18" colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style17" colspan="4">&nbsp;</td>
                                        <td class="auto-style18" colspan="2">&nbsp;</td>
                                        <td class="auto-style19">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style22">Nombre o Razón Social :
                                            <br />
                                            <asp:TextBox ID="txtNombReaTrans" runat="server" Width="273px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style22">CC/CI/RUC/Pasaporte<br />
                                            <asp:TextBox ID="txtCiReaTrans" runat="server" Width="113px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style29">&nbsp;</td>
                                        <td class="auto-style26">&nbsp;</td>
                                        <td class="auto-style16">&nbsp; &nbsp;</td>
                                        <td class="auto-style16"></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style22">Dirección :&nbsp;<br />
                                            <asp:TextBox ID="txtDirecReaTrans" runat="server" Width="429px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style22">Ciudad:&nbsp;&nbsp;<br />
                                            <asp:TextBox ID="txtCiudadReaTrans" runat="server" Width="89px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style29">Telefono<br />
                                            <asp:TextBox ID="txtTelfReaTrans" runat="server" Width="111px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td class="auto-style26">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        </td>
                                        <td class="auto-style16">&nbsp;&nbsp;
                                        </td>
                                        <td class="auto-style16"></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style21" colspan="3">
                                            <table id="TablaJuridica" runat="server">
                                                <tr>
                                                    <td>Actividad Económica:<br /> &nbsp;<asp:TextBox ID="txtCodSubActi2" runat="server" AutoPostBack="True" CssClass="configuracionControles" Height="16px" Width="20px" Enabled="False"></asp:TextBox>
                                                        &nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtDescSectorReaTrans" runat="server" Width="127px" Enabled="False"></asp:TextBox>
                                                        &nbsp;<%--<asp:Button ID="brnSectorPersTrans" runat="server" CssClass="botonesAbrePopUp" OnClick="brnSectorPersTrans_Click" Text="..." />--%>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                                    <td>Industria Nivel Act.
                                                        <br />
                                                        <asp:TextBox ID="txtSudCod2" runat="server" Width="28px" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlSubCodOcupaInd2" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="90px" OnTextChanged="ddlSubCodOcupaInd2_TextChanged" Enabled="False">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <br />
                                                        <asp:TextBox ID="txtDesOcupa2" runat="server" Width="63px" Enabled="False"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <br />
                                                        <asp:DropDownList ID="ddlDesOcupaInd2" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="90px" OnTextChanged="ddlDesOcupaInd2_TextChanged" Enabled="False">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <br />
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                                    <td>Profesión:<br />
                                                        <asp:TextBox ID="txtProfesionSocio2" runat="server" AutoPostBack="True" CssClass="configuracionControles"  Width="20px" OnTextChanged="txtProfesionSocio2_TextChanged" Enabled="False"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlProfesionSocio3" runat="server" AutoPostBack="True" CssClass="configuracionControles" Height="18px" OnTextChanged="ddlProfesionSocio3_TextChanged" Width="117px" Enabled="False">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td class="auto-style25">
                                            <br />
                                        </td>
                                        <td class="style6">
                                            &nbsp;</td>
                                        <td>&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="style1" colspan="6">
                                            <table style="width:100%;">
                                                <tr>
                                                    <td>
                                                        <table style="width:100%;">
                                                            <tr>
                                                                <td>Nombre Empresa o Lugar de trabajo :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                    <asp:TextBox ID="txtNombEmpReaTransa" runat="server" Width="288px" Enabled="False"></asp:TextBox>
                                                                </td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>Dirección:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                    <asp:TextBox ID="txtDirecTrabReaTrans" runat="server" Height="18px" Width="438px" Enabled="False"></asp:TextBox>
                                                                </td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>&nbsp;</td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td style="color: #FF0000">IDENTIFICACION DE LA TRANSACCIÓN</td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>&nbsp;</td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblOtros" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtOtros" runat="server" Width="270px" Enabled="False"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>LOS FONDOS DE LA PRESENTE TRANSACCIÓN PROVIENE DE:</td>
                                                                <td>
                                                                    <asp:TextBox ID="txtOrigFondos" runat="server" Height="67px" TextMode="MultiLine" Width="270px" Enabled="False"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>LOS FONDOS DE LA PRESENTE TRANSACCIÓN SERÁN UTILIZADOS EN:</td>
                                                                <td>
                                                                    <asp:TextBox ID="txtUtilizFondOrg" runat="server" Height="67px" TextMode="MultiLine" Width="270px" Enabled="False"></asp:TextBox>
                                                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                                                    <asp:Button ID="cmdReimprimir" runat="server" onclick="cmdReimprimir_Click" Text="Imprimir" />
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                                <td>
                                                                    TIPO DE TRANSACCIÓN:
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="chkEfectivo" Text="Efectivo" runat="server" Enabled="false" />
                                                                    <asp:CheckBox ID="chkCheque" Text="Cheque" runat="server" Enabled="false"/>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                             <asp:TextBox ID="txtsecuencia" Enabled="false" runat="server" Width="50px" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                           
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" align="center">
                                            <table style="width:100%;">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblmensaje" runat="server"></asp:Label>
                                                       
                                                    </td>
                                                </tr>
                                            </table>
                                         </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <iframe id="Iframe2" runat="server" frameborder="0"
                                    height="400px" width="700px" scrolling="auto">
                                </iframe>
                        </td>
                        </tr>
                        <tr>
                            <td>

                            </td>
                        </tr>
                    </table>  
                </div>              
                </ContentTemplate>
      <Triggers>
<%--      <asp:AsyncPostBackTrigger ControlID="cmdImprimeSol" EventName="Click" />--%>
      <asp:PostBackTrigger ControlID="cmdReimprimir" />
    </Triggers>

            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
