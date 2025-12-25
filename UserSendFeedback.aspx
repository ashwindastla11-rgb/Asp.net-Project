<%@ Page Title="Send Feedback" Language="C#" MasterPageFile="~/Site1.Master"
    AutoEventWireup="true" CodeBehind="UserSendFeedback.aspx.cs" 
    Inherits="project1.UserSendFeedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="width:500px; margin:auto; padding:20px;">
        <h2 style="text-align:center; margin-bottom:20px;">Send Your Feedback</h2>
        
        <!-- FEEDBACK MESSAGE -->
        <asp:Label ID="Label1" runat="server" Text="Your Feedback" Font-Size="Medium"></asp:Label>
        <br />
        <asp:TextBox ID="txtMsg" runat="server" TextMode="MultiLine"
            CssClass="form-control" Width="100%" Height="150px"></asp:TextBox>
        <br />
        
        <!-- SEND BUTTON -->
        <asp:Button ID="btnSend" runat="server" Text="Submit Feedback"
            CssClass="btn btn-primary" OnClick="btnSend_Click" />
        
        <br /><br />
        
        <!-- STATUS LABEL -->
        <asp:Label ID="lblStatus" runat="server" ForeColor="Green" Visible="false"></asp:Label>
    </div>
</asp:Content>