export interface WebsiteLatestStatus {
  checkedAt: string;
  httpStatusCode: number | null;
  responseTimeMs: number;
  isAvailable: boolean;
  isSlow: boolean;
  errorMessage: string | null;
}

export interface Website {
  id: number;
  name: string;
  url: string;
  description: string | null;
  monitoringIntervalMinutes: number;
  slowResponseThresholdMs: number;
  expectedStatusPolicy: string;
  isMonitoringEnabled: boolean;
  createdAt: string;
  updatedAt: string;
  latestStatus: WebsiteLatestStatus | null;
}

export interface CreateWebsiteRequest {
  name: string;
  url: string;
  description: string | null;
  monitoringIntervalMinutes: number;
  slowResponseThresholdMs: number;
  expectedStatusPolicy: string;
  isMonitoringEnabled: boolean;
}

export type UpdateWebsiteRequest = CreateWebsiteRequest;
