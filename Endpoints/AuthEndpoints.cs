using Microsoft.EntityFrameworkCore;
using TaskManegerApi.Data;
using TaskManegerApi.Models;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaskManegerApi;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace TaskManegerApi.Endpoints;

public static class AuthEndpoints
{

    public static void MapAuthEndpoints(this WebApplication app)
    {

        app.MapPost("/signup", async(AppDbContext db, RegisterRequest request) =>
        {
            bool nameExists = await db.Users.AnyAsync(u => u.Name == request.Name);
            if (nameExists == true)
            {
                return Results.BadRequest("name is already exist");
            }
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);  
        var user = new User{Name = request.Name, Password = hashedPassword};
        db.Users.Add(user);
        await db.SaveChangesAsync(); 
        return Results.Created($"/signup/{request.Name}",user.Name);        
           
        });
        
        app.MapPost("/login", async (AppDbContext db, LoginRequest request, IConfiguration config) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Name == request.Name); 
            if (user is null)
            {
                return Results.Unauthorized();
            }
            bool isCorrect = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            if (isCorrect == false)
            {
                return Results.Unauthorized();
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, Convert.ToString(user.Id))
            };
            var jwtKey = config["Jwt:Key"]!;
            var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );
            var tokenstring = new JwtSecurityTokenHandler().WriteToken(token);
            return Results.Ok(new {token = tokenstring});

        });
    }
}
