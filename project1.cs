using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


app.MapGet("/", (HttpContext context) =>
{

    var color = context.Request.Query["color"].ToString();


    string bgColor = "#f3f4f6"; 
    if (color == "red") bgColor = "#fee2e2";
    if (color == "blue") bgColor = "#dbeafe";
    if (color == "green") bgColor = "#dcfce3";


    return Results.Content($@"
    <!DOCTYPE html>
    <html lang='ru'>
    <head>
        <meta charset='UTF-8'>
        <title>Colorful Buttons - C#</title>
        <style>
            body {{
                margin: 0; font-family: sans-serif; display: flex;
                justify-content: center; align-items: center; min-height: 100vh;
                background-color: {bgColor}; transition: background-color 0.4s ease;
            }}
            .container {{
                text-align: center; padding: 40px; background: #fff;
                border-radius: 20px; box-shadow: 0 10px 30px rgba(0,0,0,0.1);
                max-width: 500px; width: 100%;
            }}
            h1 {{ margin: 0 0 10px 0; color: #111; }}
            p {{ color: #666; margin-bottom: 30px; }}
            .btn-row {{ display: flex; justify-content: center; gap: 12px; }}
            .btn {{
                padding: 12px 24px; border-radius: 10px; font-weight: 600;
                text-decoration: none; color: white; transition: all 0.2s ease;
            }}
            .btn:hover {{ transform: translateY(-2px); }}
            .btn-red {{ background: #ef4444; }}
            .btn-blue {{ background: #3b82f6; }}
            .btn-green {{ background: #10b981; }}
            .btn-reset {{ background: #ccc; color: #333; }}
        </style>
    </head>
    <body>
        <div class='container'>
            <h1>Colorful Buttons</h1>
            <p>Press the button to change color (C#)</p>
            <div class='btn-row'>
                <a href='/?color=red' class='btn btn-red'>Red</a>
                <a href='/?color=blue' class='btn btn-blue'>Blue</a>
                <a href='/?color=green' class='btn btn-green'>Green</a>
                <a href='/' class='btn btn-reset'>Reset</a>
            </div>
        </div>
    </body>
    </html>", "text/html");
});

app.Run();
