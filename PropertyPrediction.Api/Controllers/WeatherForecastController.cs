using Microsoft.AspNetCore.Mvc;
using PropertyPrediction_Api;

[ApiController]
[Route("api/[controller]")]
public class PredictController : ControllerBase
{
    [HttpPost]
    public float GetPrediction([FromBody] PropertyPriceModel.ModelInput input)
    {
        // Aceasta este singura linie importantã:
        var result = PropertyPriceModel.Predict(input);
        return result.Score;
    }
}