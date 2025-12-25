<%@ Page Title="Edit Product" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Editproductaspx.aspx.cs" Inherits="project1.Editproductaspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background-color: #f4f6f9;
            font-family: 'Segoe UI', sans-serif;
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
            border-radius: 12px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);
            padding: 20px;
            width: 95%;
            overflow-x: auto;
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
            border: none;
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
            border-bottom: 1px solid #e6e6e6;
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

        .action-buttons a,
        .action-buttons input[type="submit"],
        .action-buttons button {
            background-color: #007bff;
            color: white !important;
            padding: 6px 12px;
            border-radius: 6px;
            text-decoration: none;
            font-size: 14px;
            border: none;
            cursor: pointer;
            transition: 0.3s ease;
        }

        .action-buttons a:hover,
        .action-buttons input[type="submit"]:hover,
        .action-buttons button:hover {
            background-color: #0056b3;
        }

        .labels-section {
            margin-top: 25px;
            background: #fff;
            padding: 15px 25px;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
            text-align: center;
            width: 60%;
        }

        .labels-section p {
            margin: 5px 0;
            font-size: 16px;
            color: #333;
        }

        .labels-section span {
            font-weight: bold;
            color: #007bff;
        }

        .back-btn {
            margin-top: 25px;
            background-color: #6c757d;
            color: white;
            padding: 10px 18px;
            border: none;
            border-radius: 6px;
            font-size: 14px;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }

        .back-btn:hover {
            background-color: #5a6268;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <h2>Manage & Edit Products</h2>

        <div class="grid-container">
            <asp:GridView ID="GridView1" runat="server"
                AutoGenerateColumns="False"
                CssClass="modern-grid"
                DataKeyNames="Product_id"
                OnRowCancelingEdit="GridView1_RowCancelingEdit"
                OnRowDeleting="GridView1_RowDeleting"
                OnRowEditing="GridView1_RowEditing"
                OnRowUpdating="GridView1_RowUpdating"
                OnSelectedIndexChanging="GridView1_SelectedIndexChanging">

                <Columns>
                    <asp:CommandField ShowEditButton="True" ButtonType="Button" />
                    <asp:CommandField ShowSelectButton="True" ButtonType="Button" />
                    <asp:CommandField ShowDeleteButton="True" ButtonType="Button" />

                    <asp:BoundField DataField="Product_id" HeaderText="Product ID" ReadOnly="True" />
                    <asp:BoundField DataField="Category_id" HeaderText="Category ID" />
                    <asp:BoundField DataField="Product_name" HeaderText="Product Name" />
                    <asp:BoundField DataField="product_description" HeaderText="Description" />
                    <asp:BoundField DataField="Product_price" HeaderText="Price" />

                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <asp:Image ID="Image1" runat="server" ImageUrl='<%# Eval("Product_image") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="Product_stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="labels-section">
            <p><span>Product Name:</span> <asp:Label ID="Label1" runat="server" Text="-"></asp:Label></p>
            <p><span>Description:</span> <asp:Label ID="Label2" runat="server" Text="-"></asp:Label></p>
            <p><span>Price:</span> <asp:Label ID="Label3" runat="server" Text="-"></asp:Label></p>
            <p><span>Category:</span> <asp:Label ID="Label4" runat="server" Text="-"></asp:Label></p>
            <p><span>Stock:</span> <asp:Label ID="Label5" runat="server" Text="-"></asp:Label></p>
        </div>

        <button class="back-btn" onclick="window.location.href='AdminHomeaspx.aspx'">← Back to Admin Home</button>
    </div>
</asp:Content>
