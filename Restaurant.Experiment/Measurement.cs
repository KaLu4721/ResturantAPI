namespace Restaurant.Experiment;

// Ishod jednog poziva, za zbirnu tabelu.
public record Measurement(string Approach, bool Parsed, bool Valid, bool Correct, long DurationMs);
