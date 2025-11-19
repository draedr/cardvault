using System.Diagnostics.Eventing.Reader;
using Microsoft.AspNetCore.Mvc;

namespace CardVaultApp.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class CharactersController : Controller
{
    #region CRUD

    
    // GET Character
    [HttpGet("{id}")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Get(int Id)
    {
        return Ok(true);
    }

    // GET List of Character
    [HttpGet("{id}")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult List(int Id)
    {
        return Ok(true);
    }

    // PUT List of Character
    [HttpPut("{id}")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Add(int Id)
    {
        return Ok(true);
    }

    // PATCH List of Character
    [HttpPatch("{id}")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int Id)
    {
        return Ok(true);
    }


    // DELETE List of Character
    [HttpDelete("{id}")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int Id)
    {
        return Ok(true);
    }

    #endregion

    #region Page

    // GET SearchFilters
    [HttpGet("{id}")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetSearchFilters(int Id)
    {
        return Ok(true);
    }

    #endregion
}