<%@ Page Title="Contact" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="Contact.aspx.cs" Inherits="Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
Contact Us
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<style>
    /* Container */
    .contact-container {
        max-width: 1000px;
        margin: 60px auto;
        padding: 40px;
        background: #f8f9fa;
        border-radius: 16px;
        box-shadow: 0 6px 20px rgba(0,0,0,0.1);
    }

    h2 {
        text-align: center;
        font-weight: 700;
        color: #4F46E5;
        margin-bottom: 50px;
        font-size: 2.5rem;
    }

    /* Contact Cards */
    .contact-card {
        background: linear-gradient(135deg, #0dcaf0, #4F46E5);
        color: #fff;
        padding: 25px 20px;
        border-radius: 12px;
        display: flex;
        align-items: center;
        gap: 15px;
        transition: transform 0.3s, box-shadow 0.3s;
    }
    .contact-card:hover {
        transform: translateY(-5px);
        box-shadow: 0 10px 25px rgba(0,0,0,0.2);
    }

    .contact-card i {
        font-size: 30px;
        min-width: 40px;
    }

    .contact-card h5 {
        margin: 0;
        font-weight: 600;
    }

    .contact-card p {
        margin: 0;
        font-weight: 400;
    }

    /* Cards Layout */
    .cards-row {
        display: flex;
        flex-wrap: wrap;
        gap: 20px;
        justify-content: space-between;
        margin-bottom: 50px;
    }
    .cards-row .contact-card {
        flex: 1 1 45%;
    }

    /* Map */
    .map-container {
        border-radius: 12px;
        overflow: hidden;
        height: 400px;
        margin-bottom: 30px;
    }

    iframe {
        width: 100%;
        height: 100%;
        border: 0;
    }

    /* Social Links */
    .social-links {
        text-align: center;
        margin-top: 20px;
    }
    .social-links a {
        display: inline-block;
        margin: 0 10px;
        font-size: 1.5rem;
        color: #4F46E5;
        transition: transform 0.3s, color 0.3s;
    }
    .social-links a:hover {
        transform: translateY(-3px);
        color: #0dcaf0;
    }

    @media(max-width:768px){
        .cards-row .contact-card {
            flex: 1 1 100%;
        }
    }
</style>

<div class="contact-container">
    <h2>Contact Us</h2>

    <!-- Contact Cards -->
    <div class="cards-row">
        <div class="contact-card">
            <i class="fa fa-map-marker-alt"></i>
            <div>
                <h5>Address</h5>
                <p>123 Freelance Street, New Delhi, India</p>
            </div>
        </div>

        <div class="contact-card">
            <i class="fa fa-phone"></i>
            <div>
                <h5>Phone</h5>
                <p>+91 98765 43210</p>
            </div>
        </div>

        <div class="contact-card">
            <i class="fa fa-envelope"></i>
            <div>
                <h5>Email</h5>
                <p>support@skillhub.com</p>
            </div>
        </div>

        <div class="contact-card">
            <i class="fa fa-globe"></i>
            <div>
                <h5>Website</h5>
                <p>www.skillhub.com</p>
            </div>
        </div>
    </div>

    <!-- Map -->
    <div class="map-container">
        <iframe src="https://maps.google.com/maps?q=New%20Delhi&t=&z=13&ie=UTF8&iwloc=&output=embed"></iframe>
    </div>

    <!-- Social Media -->
    <div class="social-links">
        <a href="#"><i class="fab fa-facebook-f"></i></a>
        <a href="#"><i class="fab fa-twitter"></i></a>
        <a href="#"><i class="fab fa-linkedin-in"></i></a>
        <a href="#"><i class="fab fa-instagram"></i></a>
    </div>
</div>
</asp:Content>
