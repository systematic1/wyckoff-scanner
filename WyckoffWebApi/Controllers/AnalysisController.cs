using Microsoft.AspNetCore.Mvc;
using WyckoffScanner.Lib.Data;

namespace WyckoffWebApi.Controllers;

public class AnalysisController : Controller
{
    private readonly AnalysisRepository _analysisRepository;
    
    public AnalysisController(AnalysisRepository analysisRepository)
    {
        _analysisRepository = analysisRepository;
    }
    
    public async Task<IActionResult> Index()
    {
        var products = await _analysisRepository.GetFlaggedAsync(DateOnly.FromDateTime(DateTime.Now), CancellationToken.None);
        
        return View(products); 
    }
   
}