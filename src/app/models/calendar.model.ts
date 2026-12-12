
export interface CalendarWebsite {
  id: number;
  name: string;
}

export interface CalendarDay {
  date: string;
  totalChecks: number;
  successfulChecks: number;
  failedChecks: number;
  slowChecks: number;
  uptimePercentage: number;
  averageResponseTimeMs: number;
}

export interface CalendarResponse {
  year: number;
  month: number;
  fromUtc: string;
  toUtc: string;
  websites: CalendarWebsite[];
  days: CalendarDay[];
}

export interface CalendarCheck {
  id: number;
  websiteId: number;
  websiteName: string;
  checkedAt: string;
  httpStatusCode: number | null;
  responseTimeMs: number;
  isAvailable: boolean;
  isSlow: boolean;
  errorMessage: string | null;
}

export interface CalendarDayDetails {
  date: string;
  totalChecks: number;
  successfulChecks: number;
  failedChecks: number;
  checks: CalendarCheck[];
}
