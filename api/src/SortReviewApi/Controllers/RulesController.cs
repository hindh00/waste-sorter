using Microsoft.AspNetCore.Mvc;
using SortReviewApi.Dtos;
using SortReviewApi.Services;

namespace SortReviewApi.Controllers;

/// <summary>
/// Read-only view of rules.yaml. There is deliberately no POST/PUT/DELETE
/// here — rules.yaml is edited by hand, by design (see its own header
/// comment and waste_sorter/rules_engine.py). This controller exists so a
/// reviewer correcting a SortRecord's category can see which bin/steps a
/// category currently maps to without leaving the API.
/// </summary>
[ApiController]
[Route("api/rules")]
public class RulesController(IRulesRepository rulesRepository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<RuleDto>> GetAll()
    {
        var rules = rulesRepository.GetRules();
        var dtos = rules.Categories.Select(kv => new RuleDto(kv.Key, kv.Value.Bin, kv.Value.Steps));
        return Ok(dtos);
    }

    [HttpGet("{category}")]
    public ActionResult<RuleDto> GetByCategory(string category)
    {
        var rules = rulesRepository.GetRules();
        if (!rules.Categories.TryGetValue(category, out var rule))
        {
            return Problem($"No rule found for category '{category}'.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(new RuleDto(category, rule.Bin, rule.Steps));
    }

    [HttpGet("confidence-threshold")]
    public ActionResult<double> GetConfidenceThreshold()
    {
        return Ok(rulesRepository.GetRules().ConfidenceThreshold);
    }
}
