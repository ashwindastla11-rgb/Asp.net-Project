<%@ Page Title="Add Product" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Addproduct.aspx.cs" Inherits="project1.WebForm5" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background-color: #f5f7fa;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .form-container {
            max-width: 650px;
            margin: 60px auto;
            background: #fff;
            padding: 35px 45px;
            border-radius: 12px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.1);
        }

        .form-container h2 {
            text-align: center;
            color: #007bff;
            font-size: 26px;
            margin-bottom: 25px;
            font-weight: 700;
        }

        .form-group {
            margin-bottom: 20px;
        }

        label {
            font-weight: 600;
            color: #333;
            display: block;
            margin-bottom: 6px;
        }

        .form-control, .form-textarea, .form-file, .form-select {
            width: 100%;
            padding: 10px 12px;
            border: 1px solid #ccc;
            border-radius: 6px;
            font-size: 15px;
            outline: none;
            transition: border-color 0.3s ease;
        }

        .form-control:focus,
        .form-textarea:focus,
        .form-select:focus {
            border-color: #007bff;
        }

        .form-textarea {
            height: 100px;
            resize: none;
        }

        .form-file {
            border: none;
            padding: 6px 0;
        }

        .btn-insert {
            width: 100%;
            padding: 10px;
            background-color: #007bff;
            color: white;
            font-size: 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-weight: 600;
            transition: 0.3s ease;
        }

        .btn-insert:hover {
            background-color: #0056b3;
        }

        .status-label {
            text-align: center;
            margin-top: 15px;
            font-weight: bold;
            color: green;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="form-container">
        <h2>🛍️ Add New Product</h2>

        <div class="form-group">
            <label>Category Name</label>
            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-select" AutoPostBack="True"></asp:DropDownList>
        </div>

        <div class="form-group">
            <label>Product Name</label>
            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Product Description</label>
            <asp:TextBox ID="TextBox2" runat="server" TextMode="MultiLine" CssClass="form-textarea"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Product Price</label>
            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Product Image</label>
            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-file" />
        </div>

        <div class="form-group">
            <label>Product Stock</label>
            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control"></asp:TextBox>
        </div>

        <asp:Button ID="Button1" runat="server" Text="Insert Product" CssClass="btn-insert" OnClick="Button1_Click" />

        <asp:Label ID="Label1" runat="server" CssClass="status-label" Text=""></asp:Label>
    </div>

</asp:Content>
