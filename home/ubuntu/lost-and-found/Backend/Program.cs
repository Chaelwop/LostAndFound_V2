using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Enable static file serving (for wwwroot)
builder.Services.AddDirectoryBrowser();

var app = builder.Build();

// Configure the app to serve default files (like index.html) and static files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// In-memory storage
List<Item> lostItems = new List<Item>();
int idCounter = 1;

// Admin credentials
string adminUsername = "admin";
string adminPassword = "1234";

// Endpoints

// 1. POST /lost - Add lost item (student use)
app.MapPost("/lost", (Item item) => {
    item.Id = idCounter++;
    item.Status = "Pending"; // Default status
    lostItems.Add(item);
    return Results.Ok(new { success = true, id = item.Id });
});

// 2. GET /lost - Get all lost items (admin use)
app.MapGet("/lost", () => {
    return Results.Ok(lostItems);
});

// 3. DELETE /lost/{id} - Delete item (admin only)
app.MapDelete("/lost/{id}", (int id) => {
    var item = lostItems.FirstOrDefault(i => i.Id == id);
    if (item != null) {
        lostItems.Remove(item);
        return Results.Ok(new { success = true });
    }
    return Results.NotFound(new { success = false, message = "Item not found" });
});

// 4. PUT /lost/{id}/status - Update item status (admin only)
app.MapPut("/lost/{id}/status", (int id, StatusUpdateRequest request) => {
    var item = lostItems.FirstOrDefault(i => i.Id == id);
    if (item != null) {
        item.Status = request.Status;
        return Results.Ok(new { success = true });
    }
    return Results.NotFound(new { success = false, message = "Item not found" });
});

// 5. POST /login - Check admin credentials
app.MapPost("/login", (LoginRequest request) => {
    if (request.Username == adminUsername && request.Password == adminPassword) {
        return Results.Ok(new { success = true });
    }
    return Results.Json(new { success = false, message = "Invalid credentials" }, statusCode: 401);
});

app.Run("http://localhost:5000");

// Data Models
public class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Location { get; set; }
    public string Date { get; set; }
    public string Contact { get; set; }
    public string Status { get; set; } = "Pending"; // New field
}

public record LoginRequest(string Username, string Password);
public record StatusUpdateRequest(string Status);
