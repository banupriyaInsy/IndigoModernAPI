using IndigoCanvasWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace IndigoCanvasWebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ImageController : Controller
{
    //private readonly CWContext _context;
    private static readonly MediaType TextPlain = new("text/plain");
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("SourceImage")]
    [DisableRequestSizeLimit]
    public async Task<ActionResult<ImageDetails>> PostSourceImage()
    {
        byte[] binData = null;

        Response.ContentType = "application/json";

        if (Request.ContentType == null)
        { return BadRequest("{\"statusCode\":100,\"statusMessage\":\"Missing Image File\"}"); }

        var mediaType = new MediaType(Request.ContentType);
        if (mediaType.IsSubsetOf(TextPlain))
            return BadRequest("{\"statusCode\":101,\"statusMessage\":\"Invalid File Upload Format\"}");

        int length = Request.ContentLength.HasValue ? (int)Request.ContentLength : 0;
        if (length > 0)
        {
            using var ms = new MemoryStream(length);
            await Request.Body.CopyToAsync(ms);
            binData = ms.ToArray();
        }

        if (binData == null)
            return BadRequest("{\"statusCode\":102,\"statusMessage\":\"Missing Image File\"}");


        if (!Request.Headers.TryGetValue("Imagename", out Microsoft.Extensions.Primitives.StringValues _metaData))
        {
            //Log.Information($"Missing Image File Type");
            return BadRequest("{\"statusCode\":103,\"statusMessage\":\"Missing Image File\"}");
        }

        string basePath = "D:\\WEB_APP\\MyViz\\SISubmitted\\";

        string fullFileName = Path.Combine(basePath, _metaData);

        System.IO.File.WriteAllBytes(fullFileName, binData);

        return Ok();

    }
    [HttpPost("PRIImage")]
    [DisableRequestSizeLimit]
    public async Task<ActionResult<ImageDetails>> PostPRIImage()
    {
        byte[] binData = null;

        Response.ContentType = "application/json";

        if (Request.ContentType == null)
        { return BadRequest("{\"statusCode\":200,\"statusMessage\":\"Missing Image File\"}"); }

        var mediaType = new MediaType(Request.ContentType);
        if (mediaType.IsSubsetOf(TextPlain))
            return BadRequest("{\"statusCode\":201,\"statusMessage\":\"Invalid File Upload Format\"}");

        int length = Request.ContentLength.HasValue ? (int)Request.ContentLength : 0;
        if (length > 0)
        {
            using var ms = new MemoryStream(length);
            await Request.Body.CopyToAsync(ms);
            binData = ms.ToArray();
        }

        if (binData == null)
            return BadRequest("{\"statusCode\":202,\"statusMessage\":\"Missing Image File\"}");


        if (!Request.Headers.TryGetValue("Imagename", out Microsoft.Extensions.Primitives.StringValues _metaData))
        {
            //Log.Information($"Missing Image File Type");
            return BadRequest("{\"statusCode\":203,\"statusMessage\":\"Missing Image File\"}");
        }

        if (!Request.Headers.TryGetValue("Path", out Microsoft.Extensions.Primitives.StringValues _PathData))
        {
            //Log.Information($"Missing Image File Type");
            return BadRequest("{\"statusCode\":203,\"statusMessage\":\"Missing Path\"}");
        }


        //ImageDetails ImageDetails = new ImageDetails();
        //try
        //{
        //    ImageDetails.ImageFileName = _metaData;
        //    ImageDetails.Path = _PathData;
        //}
        //catch
        //{
        //    //Log.Information($"Fetch Failed For DP Case ID Master");
        //    return BadRequest("{\"statusCode\":9004,\"statusMessage\":\"Bad Metadata\"}");
        //}

        //string basePath = "D:\\WEB_APP\\MyViz\\SISubmitted\\";
        if (!Directory.Exists(_PathData))
        {
            Directory.CreateDirectory(_PathData);
        }

        string fullFileName = Path.Combine(_PathData, _metaData);
        try
        {
            System.IO.File.WriteAllBytes(fullFileName, binData);
        }
        catch (Exception ex)
        {
            return BadRequest("{\"statusCode\":204,\"statusMessage\":\"" + ex.Message + "\"}");
        }
        return Ok();
    }
}