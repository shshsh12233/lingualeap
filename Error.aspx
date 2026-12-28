<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="LinguaLeapWebForms.ErrorPage" %>
<%-- Friendly page for unexpected errors (Web.config customErrors). Standalone, without
     Site.master, because the master page uses the database and that may be what failed. --%>
<!DOCTYPE html>
<html lang="en" data-bs-theme="<%: ColourTheme %>">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Something went wrong - LinguaLeap</title>
    <link rel="stylesheet" href="<%: ResolveUrl("~/Content/bootstrap.min.css") %>" />
    <link rel="stylesheet" href="<%: ResolveUrl("~/Content/site.css") %>" />
</head>
<body>
    <main class="container py-5 text-center" style="max-width: 36rem;">
        <a class="navbar-brand d-inline-block mb-4" href="<%: ResolveUrl("~/Default.aspx") %>">LinguaLeap</a>
        <h1 class="h3">Something went wrong</h1>
        <p class="lead text-muted">
            Sorry, that didn't work. Nothing you did caused it. Please try again in a moment.
        </p>
        <div class="ll-actions justify-content-center mt-3">
            <a class="btn btn-primary" href="<%: ResolveUrl("~/Default.aspx") %>">Go to the home page</a>
            <a class="btn btn-outline-secondary" href="javascript:history.back()">Go back</a>
        </div>
    </main>
</body>
</html>
