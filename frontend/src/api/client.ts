import type {
  CheatSheetResponse,
  CompleteLessonResponse,
  CompleteReviewResponse,
  CourseId,
  DailyKnowledgeResponse,
  LearnedWordDto,
  MeResponse,
  PathResponse,
  ProfileDto,
  ProfileOptionsResponse,
  PushStatusResponse,
  ResolvedSentence,
  SavedSessionDto,
  SessionResponse,
  StatsResponse,
} from '../types';

export class ApiError extends Error {
  status: number;
  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

const SESSION_EXPIRED_KEY = 'lingo.sessionExpired';
let onUnauthorized: (() => void) | null = null;

export function setUnauthorizedHandler(handler: () => void) {
  onUnauthorized = handler;
}

export function consumeSessionExpiredNotice(): boolean {
  try {
    const had = sessionStorage.getItem(SESSION_EXPIRED_KEY) === '1';
    if (had) sessionStorage.removeItem(SESSION_EXPIRED_KEY);
    return had;
  } catch {
    return false;
  }
}

async function request<T>(method: string, url: string, body?: unknown): Promise<T> {
  const res = await fetch(url, {
    method,
    credentials: 'same-origin',
    headers: body !== undefined ? { 'Content-Type': 'application/json' } : undefined,
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });

  if (res.status === 204) return undefined as T;

  let data: Record<string, unknown> | null = null;
  try {
    data = await res.json();
  } catch {
    // empty body
  }

  if (!res.ok) {
    if (res.status === 401 && !url.startsWith('/api/auth/')) {
      try {
        sessionStorage.setItem(SESSION_EXPIRED_KEY, '1');
      } catch {
        // Ignore private browsing storage limits
      }
      onUnauthorized?.();
      throw new ApiError(401, 'Your session expired. Please sign in again.');
    }

    let msg = (data?.detail as string) || (data?.title as string) || `Request failed (${res.status})`;
    if (data?.errors && typeof data.errors === 'object') {
      const first = Object.values(data.errors as Record<string, string[]>).flat()[0];
      if (first) msg = first;
    }
    throw new ApiError(res.status, msg);
  }

  return data as T;
}

export const api = {
  authConfig: () => request<{ inviteRequired: boolean }>('GET', '/api/auth/config'),
  me: () => request<MeResponse>('GET', '/api/auth/me'),
  register: (username: string, password: string, inviteCode?: string) =>
    request<MeResponse>('POST', '/api/auth/register', { username, password, inviteCode: inviteCode || null }),
  login: (username: string, password: string) =>
    request<MeResponse>('POST', '/api/auth/login', { username, password }),
  changePassword: (currentPassword: string, newPassword: string) =>
    request<{ ok: boolean }>('POST', '/api/auth/change-password', { currentPassword, newPassword }),
  logout: () => request<{ ok: boolean }>('POST', '/api/auth/logout'),

  profileOptions: () => request<ProfileOptionsResponse>('GET', '/api/catalog/options'),
  saveProfile: (profile: ProfileDto) => request<ProfileDto>('PUT', '/api/profile', profile),
  updateTimeZone: (timeZoneId: string) =>
    request<{ timeZoneId: string }>('PUT', '/api/profile/timezone', { timeZoneId }),
  introduction: () => request<{ lines: ResolvedSentence[] }>('GET', '/api/profile/introduction'),

  pushStatus: () => request<PushStatusResponse>('GET', '/api/push/status'),
  pushSubscribe: (payload: { endpoint: string; p256dh: string; auth: string; reminderHours?: number[] }) =>
    request<{ ok: boolean; reminderHours: number[] }>('POST', '/api/push/subscribe', payload),
  pushUpdatePreferences: (reminderHours: number[]) =>
    request<{ ok: boolean; reminderHours: number[] }>('PUT', '/api/push/preferences', { reminderHours }),
  pushUnsubscribe: () => request<{ ok: boolean }>('DELETE', '/api/push/subscribe'),
  pushTest: () => request<{ sent: number; removedExpired: number }>('POST', '/api/push/test'),

  path: (course: CourseId = 'zh') =>
    request<PathResponse>('GET', `/api/path?course=${encodeURIComponent(course)}`),
  words: (course: CourseId = 'zh') =>
    request<{ words: LearnedWordDto[]; courseId?: CourseId; audioLang?: 'zh-CN' | 'fr-FR' }>(
      'GET',
      `/api/words?course=${encodeURIComponent(course)}`,
    ),
  stats: (course: CourseId = 'zh') =>
    request<StatsResponse>('GET', `/api/stats?course=${encodeURIComponent(course)}`),
  cheatSheet: (lessonId: string) =>
    request<CheatSheetResponse>('GET', `/api/lessons/${encodeURIComponent(lessonId)}/cheatsheet`),
  startLesson: (lessonId: string, testOnly = false) =>
    request<SessionResponse>('GET', `/api/lessons/${encodeURIComponent(lessonId)}/session?testOnly=${testOnly}`),
  completeLesson: (
    lessonId: string,
    score: number,
    meaningMissedKeys: string[] = [],
    meaningSucceededKeys: string[] = [],
  ) =>
    request<CompleteLessonResponse>('POST', `/api/lessons/${encodeURIComponent(lessonId)}/complete`, {
      score,
      meaningMissedKeys,
      meaningSucceededKeys,
    }),

  startReview: (course: CourseId = 'zh') =>
    request<SessionResponse>('GET', `/api/reviews/daily?course=${encodeURIComponent(course)}`),
  completeReview: (
    answers: { srsKey: string; correct: boolean; isToneOnly?: boolean }[],
    extraMeaningMissedKeys: string[] = [],
    course: CourseId = 'zh',
  ) =>
    request<CompleteReviewResponse>('POST', `/api/reviews/daily/complete?course=${encodeURIComponent(course)}`, {
      answers,
      extraMeaningMissedKeys,
    }),

  getSavedSession: (lessonId: string) =>
    request<SavedSessionDto>('GET', `/api/sessions/${encodeURIComponent(lessonId)}`),
  saveSession: (lessonId: string, payload: Omit<SavedSessionDto, 'lessonId'>) =>
    request<{ ok: boolean }>('PUT', `/api/sessions/${encodeURIComponent(lessonId)}`, payload),
  discardSession: (lessonId: string) =>
    request<{ ok: boolean }>('DELETE', `/api/sessions/${encodeURIComponent(lessonId)}`),

  resetProgress: () => request<{ ok: boolean }>('POST', '/api/progress/reset'),

  dailyKnowledge: (params?: { wordOffset?: number; factOffset?: number; conceptIndex?: number | null }) => {
    const qs = new URLSearchParams();
    if (params?.wordOffset) qs.set('wordOffset', String(params.wordOffset));
    if (params?.factOffset) qs.set('factOffset', String(params.factOffset));
    if (params?.conceptIndex != null) qs.set('conceptIndex', String(params.conceptIndex));
    const suffix = qs.toString() ? `?${qs.toString()}` : '';
    return request<DailyKnowledgeResponse>('GET', `/api/daily${suffix}`);
  },
  updateConceptState: (
    payload: { conceptId?: string; markRead?: boolean; setCurrentIndex?: number },
    params?: { wordOffset?: number; factOffset?: number },
  ) => {
    const qs = new URLSearchParams();
    if (params?.wordOffset) qs.set('wordOffset', String(params.wordOffset));
    if (params?.factOffset) qs.set('factOffset', String(params.factOffset));
    const suffix = qs.toString() ? `?${qs.toString()}` : '';
    return request<DailyKnowledgeResponse>('POST', `/api/daily/concepts/state${suffix}`, payload);
  },
};
