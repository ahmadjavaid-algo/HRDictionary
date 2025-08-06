// open-position.model.ts

export interface OpenPositionDto {
  positionId: string;
  experienceRequired: string;
  team: string;
  jobDescription: string;
  priority: string;
  status: string;
  technologies: string[];     // Names of techs
  techIds: string[];          // Tech IDs
  assignedTo?: string | null; // Optional user ID
  assignedToName?: string | null; // Optional display name
}

export interface OpenPositionCreateRequest {
  experienceRequired: string;
  team: string;
  jobDescription: string;
  priority: string;
  status: string;
  techIds: string[];
  createdBy: string;
  assignedTo?: string | null;  // ✅ NEW
}

export interface OpenPositionUpdateRequest extends OpenPositionCreateRequest {
  // Same fields, reuse CreateRequest interface
}
