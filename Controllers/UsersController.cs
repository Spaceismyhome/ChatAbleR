using ChatAbleR.Db;
using ChatAbleR.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ChatAbleR.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UsersController(ChatContext context) : ControllerBase
{
    private readonly ChatContext _context = context;

    [HttpGet]
    public IActionResult Get() => Ok(_context.Users.ToList());

    [HttpPost]
    public IActionResult Post([FromBody] Users user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return Ok(user);
    }
}
