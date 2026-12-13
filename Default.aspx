<%@ Page Title="" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
Home
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
<style>
    /* Hero Section */
    .hero {
        background: linear-gradient(to right, #4F46E5, #3730a3);
        color: white;
        padding: 120px 20px 80px 20px;
        text-align: center;
        border-radius: 12px;
        margin-bottom: 50px;
    }
    .hero h1 {
        font-size: 3rem;
        font-weight: 700;
    }
    .hero p {
        font-size: 1.2rem;
        margin-top: 20px;
        margin-bottom: 30px;
    }
    .btn-hero {
        background-color: #fff;
        color: #4F46E5;
        font-weight: 600;
        padding: 12px 25px;
        border-radius: 8px;
        transition: 0.3s;
    }
    .btn-hero:hover {
        background-color: #e0e0ff;
        color: #3730a3;
    }

    /* Features Section */
    .features {
        display: flex;
        flex-wrap: wrap;
        justify-content: center;
        gap: 30px;
        margin-bottom: 50px;
    }
    .feature-card {
        flex: 1 1 250px;
        max-width: 300px;
        background: #f8f9fa;
        border-radius: 12px;
        padding: 30px 20px;
        text-align: center;
        box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        transition: transform 0.3s;
    }
    .feature-card:hover {
        transform: translateY(-8px);
    }
    .feature-card i {
        font-size: 40px;
        color: #4F46E5;
        margin-bottom: 15px;
    }
    .feature-card h5 {
        font-weight: 600;
        margin-bottom: 10px;
    }
    .feature-card p {
        font-size: 14px;
        color: #555;
    }

    /* Call to Action */
    .cta {
        background: #4F46E5;
        color: white;
        padding: 60px 20px;
        text-align: center;
        border-radius: 12px;
    }
    .cta h2 {
        font-weight: 700;
        margin-bottom: 20px;
    }
    .cta p {
        font-size: 1.1rem;
        margin-bottom: 30px;
    }
</style>

<!-- Hero Section -->
<div class="hero">
    <h1>Welcome to SkillHub</h1>
    <p>Your one-stop platform to connect freelancers and clients efficiently.</p>
    <a href="Register.aspx" class="btn btn-hero">Get Started</a>
</div>

<!-- Features Section -->
<div class="features">
    <div class="feature-card">
        <i class="fa fa-briefcase"></i>
        <h5>Hire Top Talent</h5>
        <p>Find skilled freelancers for any project, big or small.</p>
    </div>
    <div class="feature-card">
        <i class="fa fa-laptop-code"></i>
        <h5>Showcase Your Skills</h5>
        <p>Freelancers can create profiles and showcase their expertise.</p>
    </div>
    <div class="feature-card">
        <i class="fa fa-shield-alt"></i>
        <h5>Secure Payments</h5>
        <p>All transactions are safe and secure with our platform.</p>
    </div>
</div>

<!-- Call to Action -->
<div class="cta">
    <h2>Ready to Get Started?</h2>
    <p>Sign up today and start connecting with top freelancers and clients.</p>
    <a href="Register.aspx" class="btn btn-light">Join Now</a>
</div>
</asp:Content>

