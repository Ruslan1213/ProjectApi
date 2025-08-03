using Project.Domain.Constants;
using Project.Domain.Models;

namespace Project.Domain.Validators;

public class ProjectValidator
{
    public static bool IsValid(ProjectDto project)
    {
        if (string.IsNullOrWhiteSpace(project.Id))
        {
            return false;
        }
        if ((project.Charts?.Any(x => string.IsNullOrEmpty(x.Timeframe) ||
            string.IsNullOrEmpty(x.Symbol))).GetValueOrDefault())
        {
            return false;
        }
        if ((project.Charts?.Any(x => x.Timeframe.Length > LengthConstants.TimeframeLength ||
            x.Symbol.Length > LengthConstants.SymbolLength)).GetValueOrDefault())
        {
            return false;
        }

        var indicators = project.Charts?
            .Where(x => x.Indicators != null)
            .SelectMany(x => x.Indicators!);

        if (indicators is null)
        {
            return true;
        }

        if (indicators.Any(x => string.IsNullOrEmpty(x.Name) || string.IsNullOrEmpty(x.Parameters)))
        {
            return false;
        }

        if (indicators.Any(x => x.Name.Length > LengthConstants.IndicatorNameLength ||
                           x.Parameters.Length > LengthConstants.IndicatorParametersLength))
        {
            return false;
        }

        return true;
    }
}
