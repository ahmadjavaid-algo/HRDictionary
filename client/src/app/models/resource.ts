export interface ResourceTechStack {
  techId: string;
  name: string;
  type: 'Primary' | 'Other';
}
export interface AssignedQuestionnaire {
  questionnaireId: string;
  title: string;
  experienceYears: number;
  createdAt: string;
  updatedAt?: string;
}

export interface ResourceListDto {
  id: string; // ✅ Already changed from resourceId to id
  fullName: string;
  email: string;
  age: number;
  experienceYears: number;
  createdAt: string;
  updatedAt: string;
  isActive: boolean;
  technologyStacks: ResourceTechStack[];
  resumePath?: string; // ✅ Newly added for resume file name/path
  interviews?: InterviewDto[];
  interviewCount: number;
  questionnaires?: AssignedQuestionnaire[];
}

export interface ResourceCreateRequest {
  fullName: string;
  email: string;
  age: number;
  experienceYears: number;
  technologies: {
    techId: string;
    type: 'Primary' | 'Other';
  }[];
  resumePath?: string; // ✅ Optional during creation
  questionnaireIds: string[];
}

export interface ResourceUpdateRequest {
  fullName: string;
  email: string;
  age: number;
  experienceYears: number;
  technologies: {
    techId: string;
    type: 'Primary' | 'Other';
  }[];
  resumePath?: string; // ✅ Optional during update
  questionnaireIds: string[];
}


export interface PagedResponseDto<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
}
export interface InterviewDto {
  interviewId: string;
  resourceId: string;
  scheduledOn: string;
  scheduledById: string;
  scheduledByName: string;
  interviewers?: string;
  feedback?: string;
  status: string;
  createdAt: string;
  updatedAt?: string;
}

export interface InterviewCreateRequest {
  scheduledOn: string;
  scheduledById: string;
  interviewers?: string;
  feedback?: string;
  status: string;
}

export interface InterviewUpdateRequest {
  scheduledOn: string;
  scheduledById: string;
  interviewers?: string;
  feedback?: string;
  status: string;
}
export interface ChartSegmentDto {
  label: string;
  count: number;
}
