import type { CourseId } from '../types';

const COURSE_KEY = 'lingo.course';

export function getActiveCourse(): CourseId {
  try {
    const v = localStorage.getItem(COURSE_KEY);
    return v === 'fr' ? 'fr' : 'zh';
  } catch {
    return 'zh';
  }
}

export function setActiveCourse(course: CourseId): void {
  try {
    localStorage.setItem(COURSE_KEY, course);
  } catch {
    // Ignore storage quota / private mode issues
  }
}

export function courseAudioLang(course: CourseId): 'zh-CN' | 'fr-FR' {
  return course === 'fr' ? 'fr-FR' : 'zh-CN';
}

export function courseForLessonId(lessonId?: string | null): CourseId {
  return lessonId?.startsWith('fr-') ? 'fr' : 'zh';
}
