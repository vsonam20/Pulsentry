
export interface AnalyticsDailyTrend {
  date: string;
  totalChecks: number;
  successfulChecks: number;
  failedChecks: number;
  slowChecks: number;
  averageResponseTimeMs: number;
}

export interface AnalyticsWebsiteBreakdown {
  websiteId: number;
  websiteName: string;
  totalChecks: number;
  successfulChecks: number;
  failedChecks: number;
  slowChecks: number;
  uptimePercentage: number | null;
  averageResponseTimeMs: number;
}

export interface AnalyticsSummary {
  fromUtc: string;
  toUtc: string;
  totalChecks: number;
  successfulChecks: number;
  failedChecks: number;
  slowChecks: number;
  uptimePercentage: number | null;
  averageResponseTimeMs: number;
  dailyTrend: AnalyticsDailyTrend[];
  websiteBreakdown: AnalyticsWebsiteBreakdown[];
}
