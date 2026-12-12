
export interface SslCheck {
  id: number;
  websiteId: number;
  websiteName: string;
  websiteUrl: string;
  checkedAt: string;
  certificateExpiryDate: string | null;
  daysRemaining: number | null;
  certificateStatus: string;
  errorMessage: string | null;
}

export interface SslHistory {
  id: number;
  websiteId: number;
  checkedAt: string;
  certificateExpiryDate: string | null;
  daysRemaining: number | null;
  certificateStatus: string;
  errorMessage: string | null;
}
