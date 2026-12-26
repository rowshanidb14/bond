<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ImportBROutView_Form.aspx.cs" Inherits="Authorise_ImportBROutView_Form" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
   

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


    <table  style="width: 100%">
    <tr>
        <td align="center" 
            style="font-size: large; color: #FFFFFF; font-weight: bold; background-color: #663300; font-family: 'times New Roman', Times, serif;" 
              colspan="6">
            Import Materials Before Read Out Form</td>
    </tr>
    <tr>
        <td class="style7">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:RadioButtonList ID="RadioGrnStatus" runat="server" RepeatDirection="Horizontal">
                <asp:ListItem Selected="True">With GRN</asp:ListItem>
                <asp:ListItem>Without GRN</asp:ListItem>
            </asp:RadioButtonList>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td  >
            &nbsp;</td>
        <td>
            File No</td>
        <td  >
            <asp:DropDownList ID="Dropfileno" runat="server" AutoPostBack="True" Width="240px" OnSelectedIndexChanged="Dropfileno_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:Button ID="Button1" runat="server" Font-Bold="True" OnClick="Button1_Click" Text="GET" Width="57px" />
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>&nbsp;</td>
    </tr>
        <tr>
            <td>&nbsp;</td>
            <td>File No</td>
            <td>
                <asp:Label ID="lblfileno" runat="server"></asp:Label>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
   <tr>
        <td >
            &nbsp;</td>
        <td>
            LC / Doc No</td>
        <td class="style5">
            <asp:Label ID="lbllcno" runat="server"></asp:Label></td>
        <td>
            &nbsp;</td>
        <td>
            LC / Doc Date</td>
        <td>
            <asp:Label ID="lbllcdate" runat="server"></asp:Label>
        </td>
    </tr>
        <tr>
        <td >
            &nbsp;</td>
        <td>
            Inv No</td>
        <td class="style5">
            <asp:Label ID="lblinvno" runat="server"></asp:Label>
            </td>
        <td>
            &nbsp;</td>
        <td>
            Inv Date</td>
        <td>
            <asp:Label ID="lblinvdate" runat="server"></asp:Label>
            </td>
    </tr>
         <tr>
            <td>&nbsp;</td>
            <td>BL/D Ch. No</td>
            <td>
                <asp:Label ID="lblbldchno" runat="server"></asp:Label></td>
            <td>&nbsp;</td>
            <td>BL/D Ch Date</td>
            <td><asp:Label ID="lblbldchdate" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Bill Of Entry</td>
            <td class="style5">
                <asp:TextBox ID="txtbillofentry" runat="server" Width="300px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
            <td>Bill Entry Date</td>
            <td>
                <asp:TextBox ID="txtbillentrydate" runat="server" Width="300px"></asp:TextBox>
                <asp:CalendarExtender ID="txtbillentrydate_CalendarExtender" runat="server" BehaviorID="txtbillentrydate_CalendarExtender" TargetControlID="txtbillentrydate">
                </asp:CalendarExtender>
            </td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            IP No</td>
        <td >
            <asp:TextBox ID="txtipno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            IP Date</td>
        <td>
            <asp:TextBox ID="txtipdate" runat="server" Width="300px"></asp:TextBox>
            
            <asp:CalendarExtender ID="txtipdate_CalendarExtender" runat="server" BehaviorID="txtipdate_CalendarExtender" TargetControlID="txtipdate">
            </asp:CalendarExtender>
            
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Bond No</td>
        <td >
            <asp:TextBox ID="txtbondno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Bond Date</td>
        <td>
            <asp:TextBox ID="txtbonddate" runat="server" Width="300px"></asp:TextBox>
            
            <asp:CalendarExtender ID="txtbonddate_CalendarExtender" runat="server" BehaviorID="txtbonddate_CalendarExtender" TargetControlID="txtbonddate">
            </asp:CalendarExtender>
            
        </td>
    </tr>
       <tr>
            <td>&nbsp;</td>
            <td>Bank Ref No</td>
            <td><asp:TextBox ID="txtbankrefno" runat="server" Width="300px"></asp:TextBox></td>
            <td>&nbsp;</td>
            <td>Bank Ref Date</td>
            <td><asp:TextBox ID="txtbankrefdate" runat="server" Width="300px"></asp:TextBox>
                
            <asp:CalendarExtender ID="CalendarExtender2" runat="server" 
                Enabled="True" TargetControlID="txtbankrefdate">
            </asp:CalendarExtender></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Mode Of Payment</td>
            <td><asp:DropDownList ID="Dropmodeofpayment" runat="server" Width="300px">
                <asp:ListItem>CIL</asp:ListItem>
                <asp:ListItem>CASH</asp:ListItem>
                <asp:ListItem>ILL</asp:ListItem>
            </asp:DropDownList></td>
            <td>&nbsp;</td>
            <td>MOP Date</td>
            <td><asp:TextBox ID="txtmodofPayDate" runat="server" Width="300px"></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender3" TargetControlID="txtmodofPayDate" runat="server"></asp:CalendarExtender>
                
            </td>
        </tr>
   
    <tr>
        <td >
            &nbsp;</td>
        <td>
            C&amp;F Agent</td>
        <td >
            <asp:Label ID="lblcnfagent" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            C&amp;F Bill</td>
        <td>
            <asp:TextBox ID="txtbillofcnf" runat="server" Width="300px"></asp:TextBox></td>
    </tr>
       
     

        <tr>
            <td>&nbsp;</td>
            <td>Remarks</td>
            <td><asp:TextBox ID="txtremarks" runat="server" Width="300px"></asp:TextBox></td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>
                
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="5">
                <asp:GridView ID="GridInvItemView" runat="server" Width="828px">
            
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView></td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td colspan="4" >
            <asp:Button ID="btnROut" runat="server" Font-Bold="True" Height="31px" Text="Invoice Read Out" Width="141px" OnClick="btnROut_Click" />
            &nbsp;<asp:Label ID="lbltotal" runat="server"></asp:Label> &nbsp;<asp:Label ID="lblremaining" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td  colspan="6" style="background-color: #800000">
            </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" class="style2" colspan="6">
            
        </td>
    </tr>
    <tr>
        <td class="style7">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
</table></ContentTemplate></asp:UpdatePanel>
</asp:Content>

