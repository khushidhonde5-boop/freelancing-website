<%@ Page Language="C#" AutoEventWireup="true" CodeFile="cs.aspx.cs" Inherits="Freelancer_cs" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Change Project Status</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-5">
        <h3 class="mb-4">Mark Project as Completed</h3>
        
        <div class="mb-3">
            <label for="ddlProjects" class="form-label">Select Project:</label>
            <asp:DropDownList ID="ddlProjects" runat="server" CssClass="form-select"></asp:DropDownList>
        </div>

        <asp:Button ID="btnMarkComplete" runat="server" Text="Mark as Completed" CssClass="btn btn-success" OnClick="btnMarkComplete_Click" />
        
        <asp:Label ID="lblMessage" runat="server" CssClass="d-block mt-3 fw-bold"></asp:Label>
    </form>
</body>
</html>