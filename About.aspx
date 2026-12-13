<%@ Page Title="About" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="About.aspx.cs" Inherits="About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
About Us
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<style>
    /* Hero Section */
    .hero {
        background: linear-gradient(135deg, #4F46E5, #0dcaf0);
        color: #fff;
        padding: 120px 20px 80px;
        text-align: center;
        border-radius: 12px;
        margin-bottom: 50px;
    }
    .hero h1 {
        font-size: 3rem;
        font-weight: 700;
        margin-bottom: 20px;
    }
    .hero p {
        font-size: 1.2rem;
        max-width: 700px;
        margin: auto;
    }

    /* Section styling */
    .section {
        margin-bottom: 60px;
    }
    .section h2 {
        font-weight: 600;
        color: #4F46E5;
        margin-bottom: 25px;
        text-align: center;
    }
    .section p {
        color: #555;
        line-height: 1.7;
        max-width: 800px;
        margin: 0 auto;
    }

    /* Stats */
    .stats {
        display: flex;
        justify-content: space-around;
        flex-wrap: wrap;
        margin-top: 40px;
        margin-bottom: 60px;
    }
    .stat {
        text-align: center;
        padding: 20px;
        flex: 1 1 200px;
    }
    .stat h3 {
        font-size: 2.5rem;
        color: #4F46E5;
        margin-bottom: 10px;
        font-weight: 700;
    }
    .stat p {
        font-weight: 500;
        color: #333;
    }

    /* Team */
    .team {
        display: flex;
        flex-wrap: wrap;
        justify-content: center;
        gap: 30px;
    }
    .team-member {
        background: #fff;
        border-radius: 12px;
        box-shadow: 0 6px 18px rgba(0,0,0,0.1);
        text-align: center;
        padding: 25px;
        transition: transform 0.3s, box-shadow 0.3s;
        width: 250px;
    }
    .team-member:hover {
        transform: translateY(-10px);
        box-shadow: 0 10px 25px rgba(0,0,0,0.2);
    }
    .team-member img {
        width: 120px;
        height: 120px;
        object-fit: cover;
        border-radius: 50%;
        margin-bottom: 15px;
    }
    .team-member h5 {
        font-weight: 600;
        margin-bottom: 5px;
    }
    .team-member p {
        color: #777;
        font-size: 14px;
    }
</style>

<!-- Hero Section -->
<div class="hero">
    <h1>About SkillHub</h1>
    <p>Connecting talented freelancers with clients worldwide. We empower professionals to grow their careers while helping businesses find the right talent efficiently.</p>
</div>

<!-- Mission Section -->
<div class="section">
    <h2>Our Mission</h2>
    <p>To create a secure and interactive platform that enables freelancers to showcase their skills and connect with clients for meaningful projects, fostering professional growth and trust.</p>
</div>

<!-- Vision Section -->
<div class="section">
    <h2>Our Vision</h2>
    <p>To become the leading global marketplace for freelancers, recognized for quality, transparency, and excellence in connecting talent with opportunity.</p>
</div>

<!-- Stats Section -->
<div class="section">
    <div class="stats">
        <div class="stat">
            <h3>500+</h3>
            <p>Projects Completed</p>
        </div>
        <div class="stat">
            <h3>300+</h3>
            <p>Freelancers Registered</p>
        </div>
        <div class="stat">
            <h3>200+</h3>
            <p>Clients Served</p>
        </div>
    </div>
</div>

<!-- Team Section -->
<div class="section">
    <h2>Meet Our Team</h2>
    <div class="team">
        <div class="team-member">
            <img src="logo/images (2).png" alt="Team Member 1" />
            <h5>John Doe</h5>
            <p>Founder & CEO</p>
        </div>
        <div class="team-member">
            <img src="logo/360_F_243123463_zTooub557xEWABDLk0jJklDyLSGl2jrr.jpg" alt="Team Member 2" />
            <h5>Jane Smith</h5>
            <p>CTO</p>
        </div>
        <div class="team-member">
            <img src="logo/images.jpeg" alt="Team Member 3" />
            <h5>Emily Johnson</h5>
            <p>Lead Designer</p>
        </div>
    </div>
</div>
</asp:Content>
