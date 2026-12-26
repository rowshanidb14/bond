<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="BondReportSearch_Form.aspx.cs" Inherits="Authorise_BondReportSearch_Form" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
    <style type="text/css">
        .style2
        {
            width: 100%;
        }
        .style3
        {
            width: 91px;
        }
        .style4
        {
            width: 8px;
        }
        .style7
        {
            width: 131px;
        }
    .style8
    {
        width: 131px;
        height: 25px;
    }
    .style9
    {
        width: 91px;
        height: 25px;
    }
    .style10
    {
        height: 25px;
    }
        .auto-style1 {
            width: 681px;
        }
        .auto-style2 {
            height: 25px;
            width: 681px;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>

          <table class="style1">
                <tr>
                    <td  align="center" colspan="3" 
                        style="font-size: large; color: #800000; font-weight: bold; background-color: #FFCCFF; font-family: 'times New Roman', Times, serif;">
                        Bond Report Searh Form</td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td style="color: #800000; font-size: medium; font-weight: bold" class="auto-style1">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                            <asp:ListItem>Invoice No</asp:ListItem>
                            <asp:ListItem Selected="True">Invoice Date</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="style8">
                        </td>
                    <td class="style9">
                        </td>
                    <td style="color: #800000; font-size: medium; font-weight: bold" 
                        class="auto-style2">
                        </td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        <asp:Label ID="lblinvno" runat="server" Text="Invoice No" Font-Bold="True"></asp:Label></td>
                    <td class="auto-style1">
                        <asp:TextBox ID="txtinvno" runat="server" Width="280px"></asp:TextBox>
                        &nbsp;<asp:AutoCompleteExtender ID="txtinvno_AutoCompleteExtender" runat="server" ServiceMethod="Searchinv" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtinvno">
                        </asp:AutoCompleteExtender></td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        <asp:Label ID="lblfrom" runat="server" Text="From Date" Font-Bold="True"></asp:Label>
                    </td>
                    <td class="auto-style1">
                        &nbsp;<asp:TextBox ID="txtinvfromdate" runat="server" Height="22px" Width="91px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtinvfromdate1" runat="server" 
                            Enabled="True" TargetControlID="txtinvfromdate">
                        </asp:CalendarExtender>
                        &nbsp;&nbsp;&nbsp;<asp:Label ID="lblto" runat="server" Text="To Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtinvtodate" runat="server" Height="22px" Width="91px"></asp:TextBox>
                        &nbsp;<asp:CalendarExtender ID="txtinvtodate2" runat="server" 
                            Enabled="True" TargetControlID="txtinvtodate">
                        </asp:CalendarExtender>
                        &nbsp;<asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="28px" onclick="Button1_Click" Text="View Register" Width="147px" />
                    </td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="auto-style1">
                        <asp:Label ID="lblmsg" runat="server" Font-Bold="True" ForeColor="#CC0000"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td bgcolor="Maroon" class="style2" colspan="3">
                    </td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="auto-style1">
                        &nbsp;</td>
                </tr>
            </table>


        </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>

