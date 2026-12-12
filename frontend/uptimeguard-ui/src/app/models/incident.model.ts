
export interface Incident {
  id: number;
  websiteId: number;
  websiteName: string;
  websiteUrl: string;
  incidentType: string;
  detectedAt: string;
  recoveredAt: string | null;
  durationSeconds: number | null;
  status: string;
  description: string;
}

export type IncidentFilter = 'All' | 'Open' | 'Resolved';
