using IndigoCanvasWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tsp;
using System;
using System.Data;
using System.Globalization;
//using System.Data.SqlClient;

namespace IndigoCanvasWebAPI.Controllers
{
    [ApiController] 
    [Route("api/[controller]")]
    public class ProjectRegisterController : Controller
    {
        private readonly IConfiguration _configuration;

        public ProjectRegisterController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [Route("RegisterProject")]
        public async Task<IActionResult> Savechanges([FromBody] RegisterProjectDto model)
        {
            try
            {
                string connStr = _configuration.GetConnectionString("cw");
                DataSet ds = new DataSet();
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = connStr;

                if (con.State == ConnectionState.Closed)
                    await con.OpenAsync();

                MySqlCommand com = new MySqlCommand();

                com = new MySqlCommand("proc_InsertIndigoTSO", con);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Mode", 1);
                com.Parameters.AddWithValue("@UserID", "IndigoCV");
                com.Parameters.AddWithValue("@Project_Id", 0);
                com.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                com.Parameters.AddWithValue("@ProjectName", model.ProjectName);
                com.Parameters.AddWithValue("@ProjectValue", model.ProjectValue != string.Empty ? model.ProjectValue : "0");
                com.Parameters.AddWithValue("@CustomerContactNo", model.CustomerContactNo);
                com.Parameters.AddWithValue("@CustomerEMailId", model.CustomerEMailId);
                com.Parameters.AddWithValue("@SiteAddress", null);
                com.Parameters.AddWithValue("@Location", null);
                com.Parameters.AddWithValue("@VizOption", "SCAD");
                com.Parameters.AddWithValue("@Priority", "Y");
                com.Parameters.AddWithValue("@DealerName", null);
                com.Parameters.AddWithValue("@DealerSAPCode", null);
                com.Parameters.AddWithValue("@IorEorMS", model.IorEorMS);
                com.Parameters.AddWithValue("@FreshPainting", model.FreshPainting);
                com.Parameters.AddWithValue("@ImageFileName1", model.ImageFileName1);
                com.Parameters.AddWithValue("@ImageFileName2", model.ImageFileName2);
                com.Parameters.AddWithValue("@ImageFileName3", model.ImageFileName3);
                com.Parameters.AddWithValue("@ImageSelected1", model.ImageSelected1);
                com.Parameters.AddWithValue("@CPBody1", null);
                com.Parameters.AddWithValue("@CPBorder1", null);
                com.Parameters.AddWithValue("@CPHighlight1", null);
                com.Parameters.AddWithValue("@CPBody2", null);
                com.Parameters.AddWithValue("@CPBorder2", null);
                com.Parameters.AddWithValue("@CPHighlight2", null);
                com.Parameters.AddWithValue("@CPBody3", null);
                com.Parameters.AddWithValue("@CPBorder3", null);
                com.Parameters.AddWithValue("@CPHighlight3", null);
                com.Parameters.AddWithValue("@CPSplRequest", null);
                com.Parameters.AddWithValue("@Depot", "IndigoCV");
                com.Parameters.AddWithValue("@DepotName", "Indigo Canvas");
                com.Parameters.AddWithValue("@DepotAd1", model.DepotAd1);
                com.Parameters.AddWithValue("@DepotAd2", model.DepotAd2);
                com.Parameters.AddWithValue("@DepotAd3", model.DepotAd3);
                com.Parameters.AddWithValue("@DepotAd4", null);
                com.Parameters.AddWithValue("@DepotPinCode", null);
                com.Parameters.AddWithValue("@DepotEmailId", null);
                com.Parameters.AddWithValue("@DepotContactName", null);
                com.Parameters.AddWithValue("@DepotContactNo", null);
                com.Parameters.AddWithValue("@FileSize", model.FileSize);
                com.Parameters.AddWithValue("@Resolution", model.Resolution);
                com.Parameters.AddWithValue("@InSyComments", model.InSyComments);
                con.Close();
                using (MySqlDataAdapter sda = new MySqlDataAdapter(com))
                {
                    sda.Fill(ds);
                }
                return Ok(ds.GetXml());
            }
            catch (Exception ex)
            {
                return StatusCode(2002, ex.Message);
            }
        }

        [HttpPost]
        [Route("Getpreviewlist")]
        public async Task<IActionResult> Getpreviewlist()
        {
            try
            {

                if (!Request.Headers.TryGetValue("OutletId", out Microsoft.Extensions.Primitives.StringValues OutletId))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":301,\"statusMessage\":\"Missing OutletId\"}");
                }

                if (!Request.Headers.TryGetValue("startDate", out Microsoft.Extensions.Primitives.StringValues startDate))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":302,\"statusMessage\":\"Missing startDate\"}");
                }

                if (!Request.Headers.TryGetValue("endDate", out Microsoft.Extensions.Primitives.StringValues endDate))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":303,\"statusMessage\":\"Missing endDate\"}");
                }


                //DateTime fromDateValue = DateTime.ParseExact(startDate.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                //DateTime toDateValue = DateTime.ParseExact(endDate.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                DateTime.TryParse(startDate.ToString(), out System.DateTime fromDateValue);
                DateTime.TryParse(endDate.ToString(), out System.DateTime toDateValue);

                string connStr = _configuration.GetConnectionString("cw");
                DataSet ds = new DataSet();
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = connStr;

                if (con.State == ConnectionState.Closed)
                    await con.OpenAsync();

                using (MySqlCommand cmd = new MySqlCommand("SP_IndigoCVPreviewlist", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Imode", 1);
                    cmd.Parameters.AddWithValue("@InUserId", OutletId.ToString());
                    cmd.Parameters.AddWithValue("@startDate", fromDateValue);
                    cmd.Parameters.AddWithValue("@endDate", toDateValue);
                    cmd.Parameters.AddWithValue("@CustContactNo", "");
                    cmd.CommandTimeout = 1600;
                    using (MySqlDataAdapter sda = new MySqlDataAdapter(cmd))
                    {
                        sda.Fill(ds);
                    }
                    con.Close();
                    return Ok(ds.GetXml());
                }
            }
            catch (Exception ex)
            {
                return StatusCode(2002, ex.Message);
            }
        }


        [HttpPost]
        [Route("GetCustpreviewlist")]
        public async Task<IActionResult> GetCustpreviewlist()
        {
            try
            {

                if (!Request.Headers.TryGetValue("OutletId", out Microsoft.Extensions.Primitives.StringValues OutletId))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":301,\"statusMessage\":\"Missing OutletId\"}");
                }

                if (!Request.Headers.TryGetValue("startDate", out Microsoft.Extensions.Primitives.StringValues startDate))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":302,\"statusMessage\":\"Missing startDate\"}");
                }

                if (!Request.Headers.TryGetValue("endDate", out Microsoft.Extensions.Primitives.StringValues endDate))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":303,\"statusMessage\":\"Missing endDate\"}");
                }

                if (!Request.Headers.TryGetValue("CustContactNo", out Microsoft.Extensions.Primitives.StringValues CustContactNo))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":303,\"statusMessage\":\"Missing Customer ContactNo\"}");
                }



                //DateTime fromDateValue = DateTime.ParseExact(startDate.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                //DateTime toDateValue = DateTime.ParseExact(endDate.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                DateTime.TryParse(startDate.ToString(), out System.DateTime fromDateValue);
                DateTime.TryParse(endDate.ToString(), out System.DateTime toDateValue);

                string connStr = _configuration.GetConnectionString("cw");
                DataSet ds = new DataSet();
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = connStr;

                if (con.State == ConnectionState.Closed)
                    await con.OpenAsync();

                using (MySqlCommand cmd = new MySqlCommand("SP_IndigoCVPreviewlist", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Imode", 1);
                    cmd.Parameters.AddWithValue("@InUserId", OutletId.ToString());
                    cmd.Parameters.AddWithValue("@startDate", fromDateValue);
                    cmd.Parameters.AddWithValue("@endDate", toDateValue);
                    cmd.Parameters.AddWithValue("@CustContactNo", CustContactNo);
                    cmd.CommandTimeout = 1600;
                    using (MySqlDataAdapter sda = new MySqlDataAdapter(cmd))
                    {
                        sda.Fill(ds);
                    }
                    con.Close();
                    return Ok(ds.GetXml());
                }
            }
            catch (Exception ex)
            {
                return StatusCode(2002, ex.Message);
            }
        }

        [HttpPost]
        [Route("InsertAlbum")]
        public async Task<IActionResult> InsertAlbum()
        {
            try
            {

                if (!Request.Headers.TryGetValue("albumGroup", out Microsoft.Extensions.Primitives.StringValues albumGroup))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":301,\"statusMessage\":\"Missing albumGroup\"}");
                }

                if (!Request.Headers.TryGetValue("Filename", out Microsoft.Extensions.Primitives.StringValues Filename))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":302,\"statusMessage\":\"Missing Filename\"}");
                }

                if (!Request.Headers.TryGetValue("OutletId", out Microsoft.Extensions.Primitives.StringValues OutletId))
                {
                    //Log.Information($"Missing Image File Type");
                    return BadRequest("{\"statusCode\":303,\"statusMessage\":\"Missing OutletId\"}");
                }


                string connStr = _configuration.GetConnectionString("IC");
                DataSet ds = new DataSet();
                SqlConnection con = new SqlConnection();
                con.ConnectionString = connStr;

                if (con.State == ConnectionState.Closed)
                    await con.OpenAsync();

                using (SqlCommand Scmd = new SqlCommand("SP_InsertAlbum", con))
                {
                    Scmd.CommandType = CommandType.StoredProcedure;
                    Scmd.Parameters.AddWithValue("@Imode", 1);
                    Scmd.Parameters.AddWithValue("@AlbumGroup", albumGroup.ToString());
                    Scmd.Parameters.AddWithValue("@LinkToImage", Filename.ToString());
                    Scmd.Parameters.AddWithValue("@OutletId", OutletId.ToString());
                    Scmd.CommandTimeout = 1600;
                    Scmd.ExecuteNonQuery();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(2002, ex.Message);
            }
        }
    }
}
