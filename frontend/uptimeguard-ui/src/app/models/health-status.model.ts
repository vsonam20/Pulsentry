export interface HealthStatus {
  service: string;
  status: string;
  databaseStatus: string;
  timestampUtc: string;
  environment: string;
}
