<%@ Page Title="View Project Status" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="ViewProjectStatus.aspx.cs" Inherits="Client_ViewProjectStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .table-wrapper {
            margin-top: 30px;
            overflow-x: auto;
        }

        .status-badge {
            padding: 6px 12px;
            border-radius: 20px;
            color: #fff;
            font-weight: 500;
        }

        .status-pending { background: #ffc107; }
        .status-inprogress { background: #17a2b8; }
        .status-completed { background: #28a745; }

        h4 {
            margin-top: 20px;
            font-weight: 600;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="container mt-4">
        <h4>Your Project Status</h4>

        <div class="table-wrapper">
            <asp:GridView ID="gvProjects" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" OnRowDataBound="gvProjects_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Project Title" />
                    <asp:BoundField DataField="FreelancerName" HeaderText="Assigned Freelancer" />
                    <asp:BoundField DataField="FreelancerEmail" HeaderText="Freelancer Email" />
                    <asp:BoundField DataField="BidAmount" HeaderText="Bid Amount" DataFormatString="{0:C}" />
                    <asp:BoundField DataField="Timeline" HeaderText="Timeline (Days)" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />

                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:HyperLink 
                                ID="hlViewPayment"
                                runat="server"
                                Text="View Payment Details"
                                CssClass="btn btn-primary btn-sm"
                                NavigateUrl='<%# Eval("ProjectId", "~/Client/ViewPaymentDetails.aspx?ProjectId={0}&FreelancerId=" + Eval("FreelancerId")) %>'
                                Visible="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <script type="text/javascript">
        // Optional: Auto-redirect when completed
        function redirectToPayment(url) {
            setTimeout(function () {
                window.location.href = url;
            }, 5000);
        }
    </script>
</asp:Content>
