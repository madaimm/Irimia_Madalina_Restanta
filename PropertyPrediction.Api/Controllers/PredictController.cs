using Microsoft.AspNetCore.Mvc;
using PropertyPrediction_Api;

[ApiController]
[Route("api/[controller]")]
public class PredictController : ControllerBase
{
    [HttpPost]
    public ActionResult<float> Post([FromBody] PropertyPriceModel.ModelInput input)
    {
        
        var prediction = PropertyPriceModel.Predict(input);
        return Ok(prediction.Score);
    }
}