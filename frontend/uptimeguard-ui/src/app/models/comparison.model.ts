
export interface WebsiteComparison {
  id: number;
  name: string;
  url: string;
  isMonitoringEnabled: boolean;
  totalChecks: number;
  successfulChecks: number;
  failedChecks: number;
  slowChecks: number;
  uptimePercentage: number | null;
  averageResponseTimeMs: number | null;
}

export interface ComparisonResponse {
  fromUtc: string;
  toUtc: string;
  totalWebsites: number;
  comparison: WebsiteComparison[];
}
