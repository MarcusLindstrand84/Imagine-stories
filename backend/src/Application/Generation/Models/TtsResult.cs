namespace ImagineStories.Application.Generation.Models;

public record TtsResult(
    byte[] AudioData,
    int DurationSeconds,
    decimal EstimatedCostUsd);