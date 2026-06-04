// src/Pulse.Dash/types/logistics.ts
// This precisely matches the PackageGrade.cs enum in .NET
export type RiskGrade =
  | "Standard"
  | "HazardHeat"
  | "HeavyFreight"
  | "SecurityCheck";

// This precisely matches the ProcessedPackageEvent.cs record in .NET
export interface TelemetryStreamItem {
  packageId: string;
  origin: string;
  weight: number;
  temperature: number;
  grade: RiskGrade;
  processedAt: string; // ISO 8601 string
}

export type ConnectionStatus = "CONNECTING" | "OPEN" | "CLOSED" | "ERROR";
