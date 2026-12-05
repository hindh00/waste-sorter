using Microsoft.Extensions.Options;
using SortReviewApi.Models;
using SortReviewApi.Options;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SortReviewApi.Services;

/// <summary>
/// Reads rules.yaml straight from disk on every call — no cache, no
/// write path. rules.yaml stays the one human-editable source of truth
/// for bin rules (see waste_sorter/rules_engine.py); this API only ever
/// reflects it back, never replaces or shadows it with a database copy.
/// </summary>
public class YamlRulesRepository(IOptions<RepoPathsOptions> options, IHostEnvironment env) : IRulesRepository
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(UnderscoredNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    public RulesFile GetRules()
    {
        var path = Path.GetFullPath(Path.Combine(env.ContentRootPath, options.Value.RulesYamlPath));
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"rules.yaml not found at '{path}'.", path);
        }

        using var reader = new StreamReader(path);
        return Deserializer.Deserialize<RulesFile>(reader) ?? new RulesFile();
    }
}
