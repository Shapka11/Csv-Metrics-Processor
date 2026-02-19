using SourceKit.Generators.Builder.Annotations;

namespace Application.Abstracts.Persistence.Queries;

[GenerateBuilder]
public sealed partial record MeasurementQuery(string[] FileNames, int LatestLimit = 10);