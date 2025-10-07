using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace SMSSender.Controllers
{
  public class SMSController : Controller
  {
    private readonly string _token = "ApiToken=";
   
    public IActionResult Index()
    {
      return View();
    }
    [HttpPost]
    public async Task<IActionResult> sendsms(string _mobile,string _message)
    {
      var _url = "https://ippanel.com/api/select";
      var _payload = new
      {
        sending_type = "webservice",
        from_number = "+985000209030",
        message = _message,
        @params = new
        {
          recipients = new []
          {
            _mobile
          }
        }
      };
      using (var client = new HttpClient()) 
      {
        client.DefaultRequestHeaders.Add("Authorization", $"AccessKey {_token}");
        var _json=JsonConvert.SerializeObject( _payload );
        var _data=new StringContent( _json ,Encoding.UTF8,"application/json" );

        var _response=await client.PostAsync(_url, _data );
        var _result= await _response.Content.ReadAsStringAsync();

        ViewBag.Result = _response.IsSuccessStatusCode ? $"message send {_result}" : $"Error in sending {_result}";
      }
      return View("Index");
    }
  }
}
