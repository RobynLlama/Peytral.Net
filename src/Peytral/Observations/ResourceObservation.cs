namespace Peytral.Observations;

public record ResourceObservation(
  string ScannerName,
  SeverityLevel Severity,
  string ResourceName,
  string ResourceLocation,
  string Summary,
  string Description
) : Observation(ScannerName, Severity, Summary, Description, $"{ResourceLocation} → {ResourceName}");
