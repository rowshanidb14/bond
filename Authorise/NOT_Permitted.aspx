<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="NOT_Permitted.aspx.cs" Inherits="Authorise_NOT_Permitted" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
  	<script>
  	    function Blink(controlId) {
  	        var control = document.getElementById(controlId);
                control.style.color = control.style.color == 'white' ? 'red' : 'white';
  	    }

  	    function CallBlink(controlId) {
  	        setInterval(function () { Blink(controlId); }, 150);
  	    }
	</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div id="mydiv" style="background-color: #000066">
    <br />
    <br />
    <br />
    <br />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <br />
    <br />
    <table  style="width:100%">
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Names="Vani" 
                    Font-Size="XX-Large" Font-Underline="True" 
                    Text="Permition denied....." Font-Italic="True" Font-Overline="True" 
                    BorderColor="#66FFFF" BorderStyle="Groove"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Names="Vani" 
                    Font-Size="XX-Large" Font-Underline="True" 
                    Text="You are not permitted for this page." 
                    ForeColor="Red"></asp:Label><br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="Label3" runat="server" Font-Bold="True" Font-Names="Vani" 
                    Font-Size="XX-Large" Font-Underline="True" 
                    Text="Contact with   Developer  ....................." 
                    ForeColor="Red"></asp:Label>

                <asp:Image ID="Image1" runat="server" Height="55px" 
                    ImageUrl="~/UImage/animated.gif" Width="69px" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Timer ID="Timer1" runat="server" Interval="7000" ontick="Timer1_Tick">
                </asp:Timer>
                <br />
            </td>
        </tr>
    </table>
    </div>
</asp:Content>

