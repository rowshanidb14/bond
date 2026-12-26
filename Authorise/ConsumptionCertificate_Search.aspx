<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ConsumptionCertificate_Search.aspx.cs" Inherits="Report_ConsumptionCertificate_Search" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
            width: 88px;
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>

          <table class="style1">
                <tr>
                    <td  align="center" colspan="3" 
                        style="font-size: large; color: #800000; font-weight: bold; background-color: #FFCCFF; font-family: 'times New Roman', Times, serif;">
                        Consumption Certificate</td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td style="color: #800000; font-size: medium; font-weight: bold">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style8">
                        </td>
                    <td class="style9">
                        </td>
                    <td style="color: #800000; font-size: medium; font-weight: bold" 
                        class="style10">
                        </td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td>
                        <asp:RadioButtonList ID="RadioButtonList2" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList2_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="293px">
                            <asp:ListItem Selected="True">Invoice NO</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>Year</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        <asp:Label ID="lblyear" runat="server" Text="Invoice NO" Font-Bold="True"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtinvno" runat="server" Width="280px"></asp:TextBox>
                        &nbsp;<asp:AutoCompleteExtender ID="txtinvno_AutoCompleteExtender" runat="server" ServiceMethod="Searchinv" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtinvno">
                        </asp:AutoCompleteExtender>
                        <asp:TextBox ID="txtyear" runat="server" Width="70px"></asp:TextBox>
                        <asp:TextBox ID="txtinvfromdate" runat="server" Height="22px" Width="91px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtinvfromdate1" runat="server" 
                            Enabled="True" TargetControlID="txtinvfromdate">
                        </asp:CalendarExtender>
                        &nbsp;<asp:TextBox ID="txtinvtodate" runat="server" Height="22px" Width="91px"></asp:TextBox>
                        <asp:CalendarExtender ID="txtinvtodate2" runat="server" 
                            Enabled="True" TargetControlID="txtinvtodate">
                        </asp:CalendarExtender>
                        &nbsp;<asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="28px" onclick="Button1_Click" Text="View Certificate" Width="147px" />
                        <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="28px" Text="Old Certificate" Width="147px" OnClick="Button2_Click" />
                    </td>
                </tr>
                <tr>
                    <td class="style7">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td>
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
                    <td>
                        &nbsp;</td>
                </tr>
            </table>


        </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>

