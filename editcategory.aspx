<%@ Page Title="Edit Category" Language="C#" MasterPageFile="~/Site1.Master"
    AutoEventWireup="true" CodeBehind="editcategory.aspx.cs" Inherits="project1.WebForm6" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background-color: #f4f6f9;
        }

        .container {
            padding: 50px;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

        h2 {
            font-size: 26px;
            color: #007bff;
            margin-bottom: 25px;
            font-weight: 700;
            text-transform: uppercase;
            text-align: center;
        }

        .grid-container {
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);
            overflow-x: auto;
            padding: 20px;
            width: 95%;
        }

        .grid-container::-webkit-scrollbar {
            height: 8px;
        }

        .grid-container::-webkit-scrollbar-thumb {
            background: #007bff;
            border-radius: 4px;
        }

        .modern-grid {
            width: 100%;
            border-collapse: collapse;
            text-align: center;
            font-family: 'Segoe UI', sans-serif;
        }

        .modern-grid th {
            background-color: #007bff;
            color: white;
            padding: 12px;
            text-transform: uppercase;
            font-weight: 600;
            border: none;
        }

        .modern-grid td {
            padding: 12px;
            border-bottom: 1px solid #ddd;
            vertical-align: middle;
        }

        .modern-grid tr:hover {
            background-color: #f1f7ff;
        }

        .modern-grid img {
            border-radius: 10px;
            width: 100px;
            height: 100px;
            object-fit: cover;
            border: 2px solid #e0e0e0;
        }

        .modern-grid .aspNetDisabled {
            color: #888 !important;
        }

        .action-buttons a, 
        .action-buttons input[type="submit"], 
        .action-buttons button {
            background-color: #007bff;
            color: white !important;
            padding: 6px 12px;
            border-radius: 6px;
            text-decoration: none;
            font-size: 14px;
            transition: background-color 0.3s ease;
        }

        .action-buttons a:hover, 
        .action-buttons input[type="submit"]:hover, 
        .action-buttons button:hover {
            background-color: #0056b3;
        }

        .info-labels {
            margin-top: 20px;
            text-align: center;
            color: #444;
            font-size: 16px;
        }

        .info-labels span {
            font-weight: bold;
            color: #007bff;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <h2>Manage & Edit Categories</h2>

        <div class="grid-container">
            <asp:GridView ID="GridView1" runat="server"
                AutoGenerateColumns="False"
                CssClass="modern-grid"
                DataKeyNames="Category_id"
                OnRowCancelingEdit="GridView1_RowCancelingEdit"
                OnRowDeleting="GridView1_RowDeleting"
                OnRowEditing="GridView1_RowEditing"
                OnRowUpdating="GridView1_RowUpdating"
                OnSelectedIndexChanging="GridView1_SelectedIndexChanging">

                <Columns>
                    <asp:CommandField ShowSelectButton="True" ButtonType="Button" />
                    <asp:CommandField ShowEditButton="True" ButtonType="Button" />
                    <asp:CommandField ShowDeleteButton="True" ButtonType="Button" />

                    <asp:BoundField DataField="Category_name" HeaderText="Name" />
                    <asp:BoundField DataField="Category_description" HeaderText="Description" />

                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <asp:Image ID="imgPreview" runat="server"
                                       ImageUrl='<%# Eval("Category_image") %>'
                                       Height="100px" Width="100px" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:FileUpload ID="FileUpload1" runat="server" />
                            <br />
                            <asp:Image ID="imgPreview" runat="server"
                                       ImageUrl='<%# Eval("Category_image") %>'
                                       Height="100px" Width="100px" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <div class="info-labels">
            <p><span>Selected Name:</span> <asp:Label ID="Label3" runat="server" Text="-"></asp:Label></p>
            <p><span>Description:</span> <asp:Label ID="Label4" runat="server" Text="-"></asp:Label></p>
        </div>
    </div>
</asp:Content>



