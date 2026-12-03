using Microsoft.AspNetCore.Mvc;
using WyckoffScanner.Lib.Data;

namespace WyckoffWebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AnalysisController : Controller
{
    private readonly AnalysisRepository _analysisRepository;
    
    public AnalysisController(AnalysisRepository analysisRepository)
    {
        _analysisRepository = analysisRepository;
    }
    
    public IActionResult Index()
    {
        var products = _analysisRepository.GetFlaggedAsync(DateOnly.FromDateTime(DateTime.Now), CancellationToken.None);
        
        return View(products); 
    }
   
}