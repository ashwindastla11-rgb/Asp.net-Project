<%@ Page Title="View Active Users" Language="C#" MasterPageFile="~/Site1.Master" 
    AutoEventWireup="true" CodeBehind="ViewActiveUsers.aspx.cs" 
    Inherits="project1.ViewActiveUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="width:90%; margin:auto; padding:20px;">
        <h2 style="text-align:center; margin-bottom:30px;">Active Users</h2>
        
        <!-- NO DATA LABEL -->
        <asp:Label ID="Label1" runat="server" 
            ForeColor="Red" 
            Font-Size="Large" 
            Visible="false">
        </asp:Label>
        
        <!-- GRIDVIEW -->
        <asp:GridView ID="GridView1" runat="server" 
            AutoGenerateColumns="False" 
            DataKeyNames="User_id"
            CssClass="table table-bordered table-striped"
            OnRowEditing="GridView1_RowEditing"
            OnRowCancelingEdit="GridView1_RowCancelingEdit"
            OnRowUpdating="GridView1_RowUpdating">
            
            <Columns>
                <asp:BoundField DataField="User_id" HeaderText="User ID" ReadOnly="True" />
                <asp:BoundField DataField="Name" HeaderText="Name" ReadOnly="True" />
                <asp:BoundField DataField="Email" HeaderText="Email" ReadOnly="True" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" ReadOnly="True" />
                <asp:BoundField DataField="Address" HeaderText="Address" ReadOnly="True" />
                <asp:BoundField DataField="Pincode" HeaderText="Pincode" ReadOnly="True" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                
                <asp:CommandField ShowEditButton="True" HeaderText="Action" />
            </Columns>
            
            <HeaderStyle BackColor="#007bff" ForeColor="White" Font-Bold="True" />
            <RowStyle BackColor="#f8f9fa" />
            <AlternatingRowStyle BackColor="White" />
        </asp:GridView>
    </div>
</asp:Content>