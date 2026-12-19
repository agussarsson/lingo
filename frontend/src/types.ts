export type CourseId = 'zh' | 'fr';
export type AudioLang = 'zh-CN' | 'fr-FR';

export interface ProfileDto {
  firstName: string;
  birthday: string; // YYYY-MM-DD
  gender: string;
  countryCode: string;
  city: string | null;
  occupationCode: string;
  hobbyCodes: string[];
  dailyGoal: number;
  timeZoneId?: string | null;
}

export interface PushStatusResponse {
  configured: boolean;
  publicKey?: string | null;
  subscribed: boolean;
  reminderHours: number[];
}

export interface MeResponse {
  userId: string;
  username: string;
  hasProfile: boolean;
  profile: ProfileDto | null;
}

export interface CatalogOption {
  code: string;
  label: string;
  emoji?: string | null;
}

export interface ProfileOptionsResponse {
  countries: CatalogOption[];
  occupations: CatalogOption[];
  hobbies: CatalogOption[];
}

export interface LessonNode {
  id: string;
  title: string;
  kind: 'words' | 'phrases' | 'practice' | 'review';
  status: 'done' | 'current' | 'in_progress' | 'locked';
  bestScore: number | null;
  hasPausedSession: boolean;
  pausedStep: number | null;
  pausedTotal: number | null;
  partsCompleted?: number;
  totalParts?: number;
}

export interface BlockDto {
  id: string;
  title: string;
  emoji: string;
  description: string;
  comingSoon: boolean;
  completedCount: number;
  totalCount: number;
  lessons: LessonNode[];
}

export interface PathResponse {
  firstName: string;
  streak: number;
  xp: number;
  dailyGoal: number;
  lessonsToday: number;
  dueReviewCount: number;
  reviewRequired: boolean;
  reviewedToday: boolean;
  block1Complete: boolean;
  weakWordCount: number;
  hasPausedReview: boolean;
  nextLessonId: string | null;
  nextLessonTitle: string | null;
  nextLessonKind: string | null;
  blocks: BlockDto[];
  courseId?: CourseId;
  audioLang?: AudioLang;
}

export interface ResolvedItem {
  id: string;
  kind: string;
  pinyin: string;
  hanzi: string;
  english: string;
  englishInSentence: string;
  personal: boolean;
  noQuiz: boolean;
  note?: string | null;
  emoji?: string | null;
}

export interface ResolvedToken {
  id?: string | null;
  pinyin: string;
  hanzi: string;
  english?: string | null;
  isPunctuation: boolean;
  personal: boolean;
}

export interface ResolvedSentence {
  id: string;
  tokens: ResolvedToken[];
  words: ResolvedToken[];
  english: string;
  literal?: string | null;
  text: string;
  hanzi: string;
  personal: boolean;
}

export interface MatchPair {
  id: string;
  pinyin: string;
  english: string;
  hanzi: string;
}

export interface WordTile {
  key: number;
  pinyin: string;
}

export interface DialogueTurnStep {
  speaker: 'partner' | 'user';
  cue?: string | null;
  sentence: ResolvedSentence;
  tiles?: WordTile[] | null;
  expectedOrder?: string[] | null;
}

export interface DialogueData {
  id: string;
  partnerName: string;
  partnerEmoji: string;
  title: string;
  turns: DialogueTurnStep[];
}

export interface FillBlankData {
  id: string;
  promptBefore: string;
  promptAfter: string;
  blankAnswer: string;
  cue: string;
  english: string;
  fullText: string;
  note?: string | null;
  typed: boolean;
  options?: string[] | null;
}

export interface SessionStep {
  type: 'intro' | 'tip' | 'learnWord' | 'learnSentence' | 'mcMeaning' | 'mcPinyin' | 'listenMeaning' | 'typePinyin' | 'typePinyinSentence' | 'tone' | 'mcSentence' | 'match' | 'build' | 'dialogue' | 'fillBlank';
  phase: 'warmup' | 'learn' | 'practice' | 'test' | 'review';
  graded: boolean;
  srsKey?: string | null;
  emoji?: string | null;
  title?: string | null;
  text?: string | null;
  item?: ResolvedItem | null;
  sentence?: ResolvedSentence | null;
  options?: string[] | null;
  answer?: string | null;
  optionItems?: Record<string, ResolvedItem> | null;
  pairs?: MatchPair[] | null;
  tiles?: WordTile[] | null;
  expectedOrder?: string[] | null;
  dialogue?: DialogueData | null;
  fillBlank?: FillBlankData | null;
}

export interface SavedSessionDto {
  lessonId: string;
  mode: 'lesson' | 'review';
  title: string;
  isIntroSummary: boolean;
  currentIndex: number;
  totalSteps: number;
  queueJson: string;
  resultsJson: string;
}

export interface SessionResponse {
  title: string;
  mode: 'lesson' | 'review';
  lessonId: string | null;
  isIntroSummary: boolean;
  steps: SessionStep[];
  part?: number;
  totalParts?: number;
  courseId?: CourseId;
  audioLang?: AudioLang;
}

export interface CompleteLessonResponse {
  passed: boolean;
  score: number;
  xpEarned: number;
  firstTime: boolean;
  isIntroSummary: boolean;
  newWords: ResolvedItem[];
  partsCompleted?: number;
  totalParts?: number;
}

export interface CompleteReviewResponse {
  correctCount: number;
  totalCount: number;
  xpEarned: number;
}

export interface LessonTip {
  title: string;
  body: string;
  example?: string | null;
}

export interface CheatSheetResponse {
  lessonId: string;
  title: string;
  kind: 'words' | 'phrases' | 'practice' | 'review';
  isCompleted: boolean;
  words: ResolvedItem[];
  sentences: ResolvedSentence[];
  tips: LessonTip[];
  courseId?: CourseId;
  audioLang?: AudioLang;
}

export interface LearnedWordDto {
  id: string;
  pinyin: string;
  hanzi: string;
  english: string;
  personal: boolean;
  note?: string | null;
  emoji?: string | null;
  leitnerBox: number;
  isWeak: boolean;
  correctCount: number;
  wrongCount: number;
}

export interface StatsResponse {
  lessonsCompleted: number;
  totalLessons: number;
  wordsLearned: number;
  wordsMastered: number;
  weakWords: number;
  currentStreak: number;
  xp: number;
  courseId?: CourseId;
}

export interface SwedishWordDto {
  id: string;
  word: string;
  partOfSpeech: string;
  meaning: string;
  example: string;
  nuance: string;
  index: number;
  total: number;
}

export interface GeneralFactDto {
  id: string;
  category: string;
  title: string;
  body: string;
  takeaway: string;
  index: number;
  total: number;
}

export interface MlConceptRefDto {
  id: string;
  order: number;
  title: string;
  index: number;
}

export interface MlConceptDto {
  order: number;
  id: string;
  arc: string;
  title: string;
  buildsOn: MlConceptRefDto[];
  intuition: string;
  mathModel: string;
  inPractice: string;
  isRead: boolean;
  index: number;
}

export interface MlConceptSummaryDto {
  order: number;
  id: string;
  arc: string;
  title: string;
  isRead: boolean;
  index: number;
}

export interface DailyKnowledgeResponse {
  date: string;
  wordOfTheDay: SwedishWordDto;
  factOfTheDay: GeneralFactDto;
  activeConcept: MlConceptDto;
  currentConceptIndex: number;
  readConceptCount: number;
  totalConcepts: number;
  allConcepts: MlConceptSummaryDto[];
}
